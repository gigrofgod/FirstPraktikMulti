using TMPro;
using UnityEngine;

public class GameStateUI : MonoBehaviour
{
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private GameObject _matchPanel;
    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _playersCountText;
    [SerializeField] private TMP_Text _winnerText; // Ссылка на новый текст

    private void Update()
    {
        if (GameManager.Instance == null) return;

        // 1. Переключаем панели в зависимости от состояния GameManager
        var state = GameManager.Instance.CurrentState.Value;
        _lobbyPanel.SetActive(state == GameManager.GameState.WaitingForPlayers);
        _matchPanel.SetActive(state == GameManager.GameState.InProgress);
        _resultsPanel.SetActive(state == GameManager.GameState.ShowingResults);

        if (state == GameManager.GameState.ShowingResults)
        {
            string results = "ИТОГИ МАТЧА:\n";

            // Используем Include, чтобы найти даже тех игроков, у которых выключена модель
            PlayerNetwork[] allPlayers = FindObjectsByType<PlayerNetwork>(FindObjectsInactive.Include);

            foreach (var p in allPlayers)
            {
                // Берем ник и очки прямо из сетевых переменных
                string pName = string.IsNullOrEmpty(p.Nickname.Value) ? "Player " + p.OwnerId : p.Nickname.Value;
                results += $"{pName}: {p.Score.Value} фрагов\n";
            }

            if (_winnerText != null) _winnerText.text = results;
        }

        // 2. Обновляем текст
        if (state == GameManager.GameState.WaitingForPlayers)
            _playersCountText.text = $"Игроков: {GameManager.Instance.ConnectedPlayers.Value} / 2";

        if (state == GameManager.GameState.InProgress)
            _timerText.text = $"Времени осталось: {Mathf.CeilToInt(GameManager.Instance.Timer.Value)}";
    }
}