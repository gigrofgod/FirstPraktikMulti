using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerShooting : NetworkBehaviour
{
    [Header("Настройки")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.8f;
    [SerializeField] private float _shootDelay = 0.25f; // Задержка под анимацию

    [Header("UI")]
    [SerializeField] private TMP_Text _ammoHUDText;

    // ВОЗВРАЩАЕМ СЕТЕВУЮ ПЕРЕМЕННУЮ (чтобы GameManager видел её)
    public readonly SyncVar<int> CurrentAmmo = new SyncVar<int>(10);

    private float _lastShotTime;
    private PlayerNetwork _playerNetwork;
    private Animator _anim;

    public override void OnStartNetwork()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
        _anim = GetComponentInChildren<Animator>();

        // Подписываемся на изменение патронов для обновления UI
        CurrentAmmo.OnChange += OnAmmoChanged;

        if (!base.Owner.IsLocalClient && _ammoHUDText != null)
        {
            _ammoHUDText.gameObject.SetActive(false);
        }

        UpdateAmmoUI(CurrentAmmo.Value);
    }

    public override void OnStopNetwork()
    {
        CurrentAmmo.OnChange -= OnAmmoChanged;
    }

    private void OnAmmoChanged(int prev, int next, bool asServer)
    {
        UpdateAmmoUI(next);
    }

    private void Update()
    {
        // Используем современную проверку владельца
        if (!base.Owner.IsLocalClient || _playerNetwork == null || !_playerNetwork.IsAlive.Value) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryShoot();
        }
    }

    private void TryShoot()
    {
        // Проверяем локально для скорости
        if (Time.time < _lastShotTime + _cooldown || CurrentAmmo.Value <= 0) return;

        _lastShotTime = Time.time;

        // 1. СРАЗУ включаем анимацию у себя
        if (_anim != null) _anim.SetTrigger("Shoot");

        // 2. Просим сервер создать пулю
        ShootServerRpc(_firePoint.position, _firePoint.forward);
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir)
    {
        if (!_playerNetwork.IsAlive.Value || CurrentAmmo.Value <= 0) return;

        // Сервер запускает анимацию у остальных
        PlayShootAnimationObserversRpc();

        // Сервер запускает таймер вылета пули
        StartCoroutine(DelayedSpawn(pos, dir));
    }

    private IEnumerator DelayedSpawn(Vector3 pos, Vector3 dir)
    {
        yield return new WaitForSeconds(_shootDelay);

        // Тратим патрон на сервере
        CurrentAmmo.Value--;

        GameObject go = Instantiate(_projectilePrefab, pos, Quaternion.LookRotation(dir));
        base.Spawn(go, base.Owner);
    }

    [ObserversRpc(ExcludeOwner = true)]
    private void PlayShootAnimationObserversRpc()
    {
        if (_anim != null) _anim.SetTrigger("Shoot");
    }

    private void UpdateAmmoUI(int count)
    {
        if (base.Owner.IsLocalClient && _ammoHUDText != null)
            _ammoHUDText.text = $"Ammo: {count}";
    }
}