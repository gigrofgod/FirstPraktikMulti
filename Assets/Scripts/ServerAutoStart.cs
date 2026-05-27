using FishNet;
using UnityEngine;

public class ServerAutoStart : MonoBehaviour
{
    private void Start()
    {
        // Проверяем: запущены ли мы в режиме "без графики" (headless)
        // Это происходит только на собранном Linux-сервере
        if (Application.isBatchMode)
        {
            Debug.Log("[SERVER] Headless mode detected. Starting server...");
            // Запускаем только серверную часть FishNet
            InstanceFinder.ServerManager.StartConnection();
        }
    }
}