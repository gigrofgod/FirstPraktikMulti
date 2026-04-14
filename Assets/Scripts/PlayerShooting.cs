using Unity.Netcode;
using UnityEngine;
using TMPro; // Не забудь добавить это для работы с текстом

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.4f;
    [SerializeField] private int _maxAmmo = 10; // Максимум патронов

    // Сетевая переменная для патронов
    public NetworkVariable<int> CurrentAmmo = new(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [SerializeField] private TMP_Text _ammoHUDText; // Ссылка на текст на экране

    private float _lastShotTime;
    private PlayerNetwork _playerNetwork;

    public override void OnNetworkSpawn()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();

        // Подписываемся на изменение патронов, чтобы обновлять текст
        CurrentAmmo.OnValueChanged += OnAmmoChanged;

        // Сразу обновляем текст при появлении
        UpdateAmmoUI(CurrentAmmo.Value);

        // Если это не наш игрок, нам не нужно видеть его счетчик патронов на своем экране
        if (!IsOwner && _ammoHUDText != null)
        {
            _ammoHUDText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!IsOwner || !_playerNetwork.IsAlive.Value) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootServerRpc(_firePoint.position, _firePoint.forward);
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir, ServerRpcParams rpc = default)
    {
        if (!_playerNetwork.IsAlive.Value) return;

        // ПРОВЕРКА ПАТРОНОВ (Валидация из ТЗ)
        if (CurrentAmmo.Value <= 0) return;

        if (Time.time < _lastShotTime + _cooldown) return;

        _lastShotTime = Time.time;

        // Уменьшаем патроны на сервере
        CurrentAmmo.Value--;

        var go = Instantiate(_projectilePrefab, pos, Quaternion.LookRotation(dir));
        var no = go.GetComponent<NetworkObject>();
        no.SpawnWithOwnership(rpc.Receive.SenderClientId);
    }

    private void OnAmmoChanged(int oldVal, int newVal)
    {
        UpdateAmmoUI(newVal);
    }

    private void UpdateAmmoUI(int count)
    {
        if (IsOwner && _ammoHUDText != null)
        {
            _ammoHUDText.text = $"Ammo: {count}";
        }
    }
}