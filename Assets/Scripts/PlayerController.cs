using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using UnityEngine;

// Данные ввода для сети
public struct PlayerMoveData : IReplicateData
{
    public float Horizontal;
    public float Vertical;
    public bool IsDashing;
    private uint _tick;
    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

// Данные для исправления позиции сервером
public struct PlayerReconcileData : IReconcileData
{
    public Vector3 Position;
    public Quaternion Rotation;
    private uint _tick;
    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

public class PlayerController : NetworkBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float _speed = 4f;       // Скорость ходьбы
    [SerializeField] private float _dashForce = 7f;   // Скорость бега (Shift)
    [SerializeField] private float _gravity = -20f;    // Сила притяжения

    private CharacterController _cc;
    private PlayerNetwork _stats;
    private Animator _anim;

    private float _verticalVelocity;
    private float _clientVisualSpeed; // Для плавности анимаций

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _stats = GetComponent<PlayerNetwork>();
        _anim = GetComponentInChildren<Animator>();
    }

    public override void OnStartNetwork()
    {
        // Подписываемся на сетевые тики
        base.TimeManager.OnTick += OnTick;
    }

    public override void OnStopNetwork()
    {
        base.TimeManager.OnTick -= OnTick;
    }

    private void OnTick()
    {
        if (base.IsOwner)
        {
            // Собираем ввод (WASD + Shift)
            PlayerMoveData md = new PlayerMoveData
            {
                Horizontal = Input.GetAxisRaw("Horizontal"),
                Vertical = Input.GetAxisRaw("Vertical"),
                IsDashing = Input.GetKey(KeyCode.LeftShift)
            };
            Replicate(md);
        }
        else
        {
            Replicate(default);
        }
    }

    public override void CreateReconcile()
    {
        // Сервер запоминает точное положение игрока для проверки
        PlayerReconcileData rd = new PlayerReconcileData
        {
            Position = transform.position,
            Rotation = transform.rotation
        };
        Reconcile(rd);
    }

    [Replicate]
    private void Replicate(PlayerMoveData md, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        // Если игрок умер, он не может двигаться
        if (!_stats.IsAlive.Value) return;

        // ВАЖНО ДЛЯ 3-ГО ЛИЦА:
        // Рассчитываем движение ОТНОСИТЕЛЬНО поворота персонажа (куда смотрим - туда идем)
        Vector3 move = (transform.right * md.Horizontal + transform.forward * md.Vertical).normalized;

        float targetSpeed = 0;
        if (move.magnitude > 0.1f)
        {
            targetSpeed = md.IsDashing ? _dashForce : _speed;
        }

        // Запоминаем скорость для Update (анимаций)
        _clientVisualSpeed = targetSpeed;

        // Применяем горизонтальную скорость
        move *= targetSpeed;

        // ГРАВИТАЦИЯ (чтобы спускаться с холмов)
        if (_cc.isGrounded)
        {
            _verticalVelocity = -2f; // Слегка прижимаем к земле
        }
        else
        {
            _verticalVelocity += _gravity * (float)base.TimeManager.TickDelta;
        }
        move.y = _verticalVelocity;

        // Физическое перемещение
        _cc.Move(move * (float)base.TimeManager.TickDelta);
    }

    [Reconcile]
    private void Reconcile(PlayerReconcileData rd, Channel channel = Channel.Unreliable)
    {
        // Если сервер заметил расхождение, он плавно вернет клиента на место
        transform.position = rd.Position;
        transform.rotation = rd.Rotation;
    }

    private void Update()
    {
        // Работаем с анимациями только если есть аниматор
        if (_anim == null || _anim.runtimeAnimatorController == null) return;

        // Плавно подводим параметр Speed в аниматоре к текущей скорости
        float currentAnimSpeed = _anim.GetFloat("Speed");
        float newAnimSpeed = Mathf.Lerp(currentAnimSpeed, _clientVisualSpeed, Time.deltaTime * 10f);

        _anim.SetFloat("Speed", newAnimSpeed);
    }
}