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
        if (!base.IsServerInitialized || !base.IsSpawned) return;

        var target = other.GetComponent<PlayerNetwork>();

        if (target != null && target.IsAlive.Value)
        {
            // Проверяем ID владельца пули и ID цели
            if (target.OwnerId == base.OwnerId) return;

            target.HP.Value = Mathf.Max(0, target.HP.Value - _damage);

            if (target.HP.Value <= 0)
            {
                // base.Owner — это объект типа NetworkConnection. 
                // В FishNet v4+ мы проверяем, существует ли он, прежде чем брать FirstObject.
                if (base.Owner != null && base.Owner.FirstObject != null)
                {
                    var killer = base.Owner.FirstObject.GetComponent<PlayerNetwork>();
                    if (killer != null)
                    {
                        killer.Score.Value++;
                    }
                }
            }
            base.Despawn();
        }
    }
}