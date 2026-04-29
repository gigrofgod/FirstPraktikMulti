using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using UnityEngine;

// Структуры остаются такими же
public struct MoveData : IReplicateData
{
    public float Horizontal;
    public float Vertical;
    private uint _tick;
    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

public struct ReconcileData : IReconcileData
{
    public Vector3 Position;
    private uint _tick;
    public void Dispose() { }
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
}

public class PlayerMovementPredicted : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;
    private CharacterController _cc;
    private PlayerNetwork _playerNetwork;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _playerNetwork = GetComponent<PlayerNetwork>();
    }

    public override void OnStartNetwork()
    {
        base.TimeManager.OnTick += OnTick;
    }

    public override void OnStopNetwork()
    {
        base.TimeManager.OnTick -= OnTick;
    }

    private void OnTick()
    {
        // Клиент собирает ввод и отправляет серверу
        if (base.IsOwner)
        {
            MoveData md = new MoveData
            {
                Horizontal = Input.GetAxisRaw("Horizontal"),
                Vertical = Input.GetAxisRaw("Vertical")
            };
            Replicate(md);
        }
        else
        {
            Replicate(default);
        }

        // ВНИМАНИЕ: Мы убрали отсюда вызов Reconcile! 
        // В новых версиях FishNet делает это сам через метод CreateReconcile ниже.
    }

    // НОВЫЙ ОБЯЗАТЕЛЬНЫЙ МЕТОД ДЛЯ FISHNET v4+
    // Этот метод вызывается автоматически только на сервере
    public override void CreateReconcile()
    {
        ReconcileData rd = new ReconcileData { Position = transform.position };
        Reconcile(rd);
    }

    [Replicate]
    private void Replicate(MoveData md, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        if (!_playerNetwork.IsAlive.Value) return;

        Vector3 move = new Vector3(md.Horizontal, 0f, md.Vertical).normalized;
        _cc.Move(move * _speed * (float)base.TimeManager.TickDelta);
    }

    [Reconcile]
    private void Reconcile(ReconcileData rd, Channel channel = Channel.Unreliable)
    {
        transform.position = rd.Position;
    }
}