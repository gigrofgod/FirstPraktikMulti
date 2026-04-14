using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 20f;
    [SerializeField] private int _damage = 25;

    private void Update()
    {
        // Пуля просто летит вперед
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);

        // Чтобы пули не летели вечно, сервер удаляет их через 3 секунды
        if (IsServer && NetworkObject.IsSpawned)
        {
            // Здесь можно добавить таймер удаления, если нужно
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Урон наносит ТОЛЬКО сервер
        if (!IsServer) return;

        var target = other.GetComponent<PlayerNetwork>();
        if (target != null)
        {
            // Не бьем самого себя
            if (target.OwnerClientId == OwnerClientId) return;

            // Наносим урон
            target.HP.Value = Mathf.Max(0, target.HP.Value - _damage);

            // Удаляем пулю
            GetComponent<NetworkObject>().Despawn();
        }
    }
}