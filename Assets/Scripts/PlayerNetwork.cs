using Unity.Netcode;
using UnityEngine;
using System.Collections;
using Unity.Collections;
using TMPro; // Добавили для работы с таймером

public class PlayerNetwork : NetworkBehaviour
{
    [Header("Сетевые переменные")]
    public NetworkVariable<int> HP = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> IsAlive = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<FixedString32Bytes> Nickname = new("", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [Header("Ссылки на объекты")]
    [SerializeField] private GameObject _visualModel;
    [SerializeField] private GameObject _uiCanvas;

    // НОВОЕ: Текст таймера (перетяни из HUD_Canvas)
    [SerializeField] private TMP_Text _respawnTimerText;

    public override void OnNetworkSpawn()
    {
        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;

        UpdateVisuals(IsAlive.Value);

        // Изначально выключаем таймер для всех
        if (_respawnTimerText != null) _respawnTimerText.gameObject.SetActive(false);

        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    private void OnHpChanged(int prev, int next)
    {
        if (!IsServer) return;

        if (next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            // Теперь передаем в корутину информацию, что нужно показать таймер владельцу
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        float timeLeft = 3f;

        // Цикл отсчета таймера
        while (timeLeft > 0)
        {
            // RPC для обновления таймера на экране только у того, кто умер
            UpdateRespawnTimerClientRpc(timeLeft);

            yield return new WaitForSeconds(0.1f);
            timeLeft -= 0.1f;
        }

        // Скрываем таймер по окончании
        UpdateRespawnTimerClientRpc(0);

        // Логика перемещения в точку спавна
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("Respawn");
        if (spawnPoints.Length > 0)
        {
            int randomIndex = Random.Range(0, spawnPoints.Length);
            transform.position = spawnPoints[randomIndex].transform.position;
        }

        HP.Value = 100;

        if (TryGetComponent(out PlayerShooting shooting))
        {
            shooting.CurrentAmmo.Value = 10;
        }

        IsAlive.Value = true;
    }

    // Этот метод заставит текст появиться ТОЛЬКО на экране умершего игрока
    [ClientRpc]
    private void UpdateRespawnTimerClientRpc(float time)
    {
        if (!IsOwner) return; // Видит только владелец

        if (time > 0)
        {
            _respawnTimerText.gameObject.SetActive(true);
            _respawnTimerText.text = $"Respawning in: {time:F1}s";
        }
        else
        {
            _respawnTimerText.gameObject.SetActive(false);
        }
    }

    private void OnIsAliveChanged(bool prev, bool next)
    {
        UpdateVisuals(next);
    }

    private void UpdateVisuals(bool isVisible)
    {
        if (_visualModel != null) _visualModel.SetActive(isVisible);
        if (_uiCanvas != null) _uiCanvas.SetActive(isVisible);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string name)
    {
        Nickname.Value = name;
    }
}