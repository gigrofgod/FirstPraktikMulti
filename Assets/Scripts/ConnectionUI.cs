using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private GameObject _menuPanel; // НОВОЕ: Ссылка на всё меню (Canvas или Panel)

    public static string PlayerNickname { get; private set; } = "Player";

    public void StartAsHost()
    {
        SaveNickname();
        NetworkManager.Singleton.StartHost();
        HideMenu(); // НОВОЕ: Прячем меню
    }

    public void StartAsClient()
    {
        SaveNickname();
        NetworkManager.Singleton.StartClient();
        HideMenu(); // НОВОЕ: Прячем меню
    }

    private void HideMenu()
    {
        // Если мы перетащили объект в инспекторе, он выключится
        if (_menuPanel != null)
        {
            _menuPanel.SetActive(false);
        }
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;
        PlayerNickname = string.IsNullOrWhiteSpace(rawValue) ? "Player" : rawValue.Trim();
    }
}