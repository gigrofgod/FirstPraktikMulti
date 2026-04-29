using FishNet.Object;
using TMPro;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;

    // Эти методы будут вызываться из PlayerNetwork через SyncVar хуки
    public void UpdateHpUI(int value)
    {
        if (_hpText != null) _hpText.text = $"HP: {value}";
    }

    public void UpdateNicknameUI(string value)
    {
        if (_nicknameText != null) _nicknameText.text = value;
    }
}