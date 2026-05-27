using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;
using System.Collections;
using Unity.Collections;

public class PlayerNetwork : NetworkBehaviour
{
    [Header("Сетевые переменные")]
    public readonly SyncVar<int> HP = new SyncVar<int>(100);
    public readonly SyncVar<bool> IsAlive = new SyncVar<bool>(true);
    public readonly SyncVar<string> Nickname = new SyncVar<string>("");
    public readonly SyncVar<int> Score = new SyncVar<int>(0);


    [Header("Ссылки на объекты")]
    [SerializeField] private GameObject _visualModel;
    [SerializeField] private GameObject _uiCanvas;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _respawnTimerText; // Текст таймера в HUD_Canvas

    public override void OnStartNetwork()
    {
        // Подписки
        HP.OnChange += OnHpChanged;
        Nickname.OnChange += OnNicknameChanged;
        IsAlive.OnChange += OnIsAliveChanged;

        // Ник для владельца
        if (base.Owner.IsLocalClient)
        {
            SetNicknameServerRpc(ConnectionUI.PlayerNickname);
            UpdateNicknameUI(ConnectionUI.PlayerNickname);
            if (_respawnTimerText != null) _respawnTimerText.gameObject.SetActive(false);
        }

        // Стартовое обновление визуала
        UpdateHpUI(HP.Value);
        UpdateVisuals(IsAlive.Value);
        if (!string.IsNullOrEmpty(Nickname.Value)) UpdateNicknameUI(Nickname.Value);
    }

    public override void OnStopNetwork()
    {
        HP.OnChange -= OnHpChanged;
        Nickname.OnChange -= OnNicknameChanged;
        IsAlive.OnChange -= OnIsAliveChanged;
    }

    private void OnHpChanged(int prev, int next, bool asServer)
    {
        UpdateHpUI(next);
        if (asServer && next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(3f);

        // Телепортация
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("Respawn");
        if (spawnPoints.Length > 0)
            transform.position = spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position;

        // Восстановление данных
        HP.Value = 100;

        // Восстановление патронов (Этап 4 самостоятельная часть)
        if (TryGetComponent(out PlayerShooting shooting))
        {
            shooting.CurrentAmmo.Value = 10;
        }

        IsAlive.Value = true;
    }

    private void OnIsAliveChanged(bool prev, bool next, bool asServer)
    {
        UpdateVisuals(next);

        // Показ таймера ТОЛЬКО владельцу (база Owner.IsLocalClient)
        if (base.Owner.IsLocalClient && _respawnTimerText != null)
        {
            if (!next) // Если умер
            {
                StopCoroutine(nameof(LocalTimerUI));
                StartCoroutine(LocalTimerUI());
            }
            else // Если воскрес
            {
                _respawnTimerText.gameObject.SetActive(false);
            }
        }
    }

    // КОММЕНТАРИЙ: Этот метод теперь ОДИН во всем скрипте
    private IEnumerator LocalTimerUI()
    {
        _respawnTimerText.gameObject.SetActive(true);
        float time = 3f;
        while (time > 0)
        {
            _respawnTimerText.text = $"Respawning in: {time:F1}s";
            yield return new WaitForSeconds(0.1f);
            time -= 0.1f;
        }
        _respawnTimerText.gameObject.SetActive(false);
    }

    private void OnNicknameChanged(string prev, string next, bool asServer) => UpdateNicknameUI(next);

    private void UpdateHpUI(int value) { if (_hpText != null) _hpText.text = $"HP: {value}"; }

    private void UpdateNicknameUI(string value)
    {
        string finalName = string.IsNullOrEmpty(value) ? "Player" : value;
        if (_nicknameText != null) _nicknameText.text = finalName;
    }

    private void UpdateVisuals(bool isVisible)
    {
        if (_visualModel != null) _visualModel.SetActive(isVisible);
        if (_uiCanvas != null) _uiCanvas.SetActive(isVisible);
    }

    [ServerRpc]
    public void SetNicknameServerRpc(string nickname) => Nickname.Value = nickname;

}