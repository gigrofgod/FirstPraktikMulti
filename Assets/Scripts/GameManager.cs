using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using System.Collections;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public enum GameState { WaitingForPlayers, InProgress, ShowingResults }

    [Header("Настройки")]
    [SerializeField] private int _requiredPlayers = 2;
    [SerializeField] private float _matchTime = 60f;

    // В FishNet v4+ используем только такой формат синхронизации:
    public readonly SyncVar<GameState> CurrentState = new SyncVar<GameState>(GameState.WaitingForPlayers);
    public readonly SyncVar<float> Timer = new SyncVar<float>(0f);
    public readonly SyncVar<int> ConnectedPlayers = new SyncVar<int>(0);

    private void Awake() => Instance = this;

    public override void OnStartNetwork()
    {
        // Подписываемся на изменения состояния (для UI)
        CurrentState.OnChange += OnStateChanged;
    }

    public override void OnStopNetwork()
    {
        CurrentState.OnChange -= OnStateChanged;
    }

    public override void OnStartServer()
    {
        // Только сервер слушает подключения
        base.ServerManager.OnRemoteConnectionState += OnPlayerConnectionChanged;
    }

    private void OnPlayerConnectionChanged(NetworkConnection conn, FishNet.Transporting.RemoteConnectionStateArgs args)
    {
        if (!base.IsServerInitialized) return;

        // Обновляем количество игроков через .Value
        ConnectedPlayers.Value = base.ServerManager.Clients.Count;

        if (CurrentState.Value == GameState.WaitingForPlayers && ConnectedPlayers.Value >= _requiredPlayers)
        {
            StartMatch();
        }
    }

    private void StartMatch()
    {
        CurrentState.Value = GameState.InProgress;
        Timer.Value = _matchTime;
        Debug.Log("[Server] Матч начался!");
    }

    private void Update()
    {
        if (!base.IsServerInitialized || CurrentState.Value != GameState.InProgress) return;

        // Считаем время на сервере
        Timer.Value -= Time.deltaTime;

        if (Timer.Value <= 0)
        {
            EndMatch();
        }
    }

    private void EndMatch()
    {
        CurrentState.Value = GameState.ShowingResults;
        Debug.Log("[Server] Матч окончен!");
        Invoke(nameof(ResetToLobby), 5f);
    }

    private void ResetToLobby()
    {
        Debug.Log("[Server] Сброс раунда. Очистка данных и патронов...");

        // 1. Ищем всех игроков
        PlayerNetwork[] allPlayers = FindObjectsByType<PlayerNetwork>(FindObjectsInactive.Include);

        foreach (var player in allPlayers)
        {
            // Сбрасываем основные статы
            player.HP.Value = 100;
            player.Score.Value = 0;
            player.IsAlive.Value = true;

            // НОВОЕ: Находим скрипт стрельбы и восстанавливаем патроны
            if (player.TryGetComponent(out PlayerShooting shooting))
            {
                shooting.CurrentAmmo.Value = 10; // Ставим 10 патронов (или сколько у тебя по дефолту)
            }
        }

        // 2. Обновляем счетчик людей и состояние
        ConnectedPlayers.Value = base.ServerManager.Clients.Count;
        CurrentState.Value = GameState.WaitingForPlayers;

        // 3. Автостарт следующего раунда
        if (ConnectedPlayers.Value >= _requiredPlayers)
        {
            Invoke(nameof(StartMatch), 2f);
        }
    }

    private void OnStateChanged(GameState prev, GameState next, bool asServer)
    {
        // Здесь мы позже напишем код для переключения панелей UI
        Debug.Log($"[Client] Состояние игры изменилось на: {next}");
    }
}