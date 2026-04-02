using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    // Ссылка на наш скрипт с данными (чтобы знать, кто МЫ)
    [SerializeField] private PlayerNetwork _playerNetwork;

    // Сколько урона наносим за один удар (по ТЗ это 10)
    [SerializeField] private int _damage = 10;

    void Update()
    {
        // 1. Проверяем: мы ли хозяин этого персонажа? 
        // Если нет — выходим, иначе мы будем бить всеми игроками сразу одной кнопкой.
        if (!IsOwner) return;

        // 2. Добавляем кнопку атаки (например, Пробел)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Здесь нам нужно найти цель. 
            // Для практики сделаем так: ищем ближайшего игрока.
            FindAndAttackTarget();
        }
    }

    private void FindAndAttackTarget()
    {
        // Ищем всех игроков на сцене
        PlayerNetwork[] allPlayers = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None);

        foreach (var potentialTarget in allPlayers)
        {
            // Условие из ТЗ: Игрок не должен иметь возможности атаковать самого себя.
            if (potentialTarget != _playerNetwork)
            {
                // Если это не мы — вызываем метод атаки
                TryAttack(potentialTarget);
                break; // Бьем только одного за раз
            }
        }
    }

    public void TryAttack(PlayerNetwork target)
    {
        // Атаку инициирует только локальный владелец объекта.
        if (!IsOwner || target == null) return;

        // 3. Отправляем запрос на сервер через ServerRpc
        // Передаем уникальный сетевой ID цели (NetworkObjectId)
        DealDamageServerRpc(target.NetworkObjectId, _damage);
    }

    // [ServerRpc] означает, что этот метод запустится ТОЛЬКО на компьютере Сервера (Хоста)
    [ServerRpc]
    private void DealDamageServerRpc(ulong targetObjectId, int damage)
    {
        // Сервер проверяет, существует ли цель среди заспавненных сетевых объектов.
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
            return;

        // Достаем скрипт PlayerNetwork у цели
        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();

        // Проверка: не бьем ли мы пустоту или самих себя (на всякий случай)
        if (targetPlayer == null || targetPlayer == _playerNetwork)
            return;

        // 4. ГЛАВНАЯ ЛОГИКА (на сервере):
        // Ограничиваем здоровье снизу нулем (по ТЗ оно не должно уходить ниже 0).
        int nextHp = Mathf.Max(0, targetPlayer.HP.Value - damage);

        // Сервер меняет значение NetworkVariable. 
        // Как только он это сделает, НОВОЕ ЗНАЧЕНИЕ само разлетится всем игрокам через сеть.
        targetPlayer.HP.Value = nextHp;
    }
}