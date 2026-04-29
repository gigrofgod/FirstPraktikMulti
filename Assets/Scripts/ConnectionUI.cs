using TMPro;
using FishNet;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private GameObject _menuPanel; // ВОТ ЭТА СТРОКА НУЖНА (для скрытия меню)

    public static string PlayerNickname { get; private set; } = "Player";

    public void StartAsHost()
    {
        SaveNickname();
        FishNet.InstanceFinder.ServerManager.StartConnection();
        FishNet.InstanceFinder.ClientManager.StartConnection();
        HideMenu(); // Выключаем меню
    }

    public void StartAsClient()
    {
        SaveNickname();
        FishNet.InstanceFinder.ClientManager.StartConnection();
        HideMenu(); // Выключаем меню
    }

    private void HideMenu()
    {
        if (_menuPanel != null)
        {
            _menuPanel.SetActive(false);
        }
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;
        // Если поле пустое — пишем "Player", если нет — берем текст из поля
        PlayerNickname = string.IsNullOrWhiteSpace(rawValue) ? "Player" : rawValue.Trim();
    }
}