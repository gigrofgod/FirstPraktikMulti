using FishNet.Object;
using FishNet.Object.Synchronizing; // Добавили для SyncVar
using UnityEngine;
using TMPro;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.4f;
    [SerializeField] private TMP_Text _ammoHUDText;

    // НОВОЕ: Патроны теперь сетевая переменная. Сервер меняет - все видят.
    public readonly SyncVar<int> CurrentAmmo = new SyncVar<int>(10);

    private float _lastShotTime;
    private PlayerNetwork _playerNetwork;

    public override void OnStartNetwork()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();

        // Подписываемся на изменение патронов для обновления UI
        CurrentAmmo.OnChange += OnAmmoChanged;

        if (!base.Owner.IsLocalClient && _ammoHUDText != null)
            _ammoHUDText.gameObject.SetActive(false);

        UpdateAmmoUI(CurrentAmmo.Value);
    }

    private void OnAmmoChanged(int prev, int next, bool asServer)
    {
        UpdateAmmoUI(next);
    }

    private void Update()
    {
        if (!base.IsOwner || !_playerNetwork.IsAlive.Value) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootServerRpc(_firePoint.position, _firePoint.forward);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir)
    {
        if (!_playerNetwork.IsAlive.Value) return;
        if (CurrentAmmo.Value <= 0) return; // Проверка патронов
        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;

        // Уменьшаем патроны на сервере
        CurrentAmmo.Value--;

        var go = Instantiate(_projectilePrefab, pos, Quaternion.LookRotation(dir));
        base.Spawn(go, base.Owner);
    }

    private void UpdateAmmoUI(int count)
    {
        // Используем более точную проверку, которая работает везде, 
        // включая момент появления игрока
        if (base.Owner.IsLocalClient && _ammoHUDText != null)
        {
            _ammoHUDText.text = $"Ammo: {count}";
        }
    }
}