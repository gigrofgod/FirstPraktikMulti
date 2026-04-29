using FishNet.Object;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed = 20f;
    [SerializeField] private int _damage = 25;

    private void Update()
    {
        // Используем более точную проверку для FishNet v4+
        if (base.NetworkObject == null || !base.NetworkObject.IsSpawned) return;

        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Только сервер решает судьбу пули
        if (!base.IsServerInitialized) return;

        // Если объект уже начинает деспавниться, выходим, чтобы не было ошибок в консоли
        if (!base.NetworkObject.IsSpawned) return;

        var target = other.GetComponent<PlayerNetwork>();
        if (target != null)
        {
            if (target.OwnerId == base.OwnerId) return;

            target.HP.Value = Mathf.Max(0, target.HP.Value - _damage);

            // В FishNet v4+ вызываем деспавн у самого объекта
            base.Despawn();
        }
    }
}