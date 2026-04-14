using Unity.Netcode;
using UnityEngine;

public class HealthPickup : NetworkBehaviour
{
    [SerializeField] private int _healAmount = 40; // Сколько здоровья восстановит

    private PickupManager _manager;
    private Vector3 _spawnPosition;

    // Этот метод вызовет менеджер, когда создаст аптечку на карте
    public void Init(PickupManager manager)
    {
        _manager = manager;
        _spawnPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. ПРАВИЛО: Обрабатывать подбор может ТОЛЬКО сервер
        if (!IsServer) return;

        // Пытаемся найти скрипт игрока у того, кто вошел в триггер
        var player = other.GetComponent<PlayerNetwork>();

        if (player != null)
        {
            // 2. ВАЛИДАЦИЯ (из ТЗ):
            // - Мертвый игрок не должен подбирать аптечки
            if (!player.IsAlive.Value) return;

            // - Аптечка не должна помогать, если у игрока уже полное HP (100)
            if (player.HP.Value >= 100) return;

            // 3. ЛЕЧЕНИЕ: Добавляем HP, но не больше 100
            player.HP.Value = Mathf.Min(100, player.HP.Value + _healAmount);

            // 4. РЕСПАВН: Сообщаем менеджеру, что аптечку подобрали в этой точке
            _manager.OnPickedUp(_spawnPosition);

            // 5. УДАЛЕНИЕ: Убираем аптечку из сети (она исчезнет у всех)
            GetComponent<NetworkObject>().Despawn();
        }
    }
}