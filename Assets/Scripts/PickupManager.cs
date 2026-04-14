using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _healthPickupPrefab; // Префаб аптечки
    [SerializeField] private Transform[] _spawnPoints;       // Список точек на карте
    [SerializeField] private float _respawnDelay = 10f;      // Задержка по ТЗ

    private void Start()
    {
        // Менеджер активен только на сервере/хосте
        // Запускаем проверку: когда NetworkManager будет готов, спавним всё
        StartCoroutine(WaitForServerAndSpawn());
    }

    private IEnumerator WaitForServerAndSpawn()
    {
        // Ждем, пока сервер реально запустится
        while (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
        {
            yield return new WaitForSeconds(0.5f);
        }

        // Спавним аптечки во всех точках из списка
        foreach (var point in _spawnPoints)
        {
            SpawnPickup(point.position);
        }
    }

    // Этот метод вызывается из скрипта аптечки, когда её подобрали
    public void OnPickedUp(Vector3 position)
    {
        StartCoroutine(RespawnAfterDelay(position));
    }

    private IEnumerator RespawnAfterDelay(Vector3 position)
    {
        // Ждем 10 секунд по ТЗ
        yield return new WaitForSeconds(_respawnDelay);
        SpawnPickup(position);
    }

    private void SpawnPickup(Vector3 position)
    {
        // 1. Создаем объект на сервере
        var go = Instantiate(_healthPickupPrefab, position, Quaternion.identity);

        // 2. Инициализируем (даем аптечке ссылку на этот менеджер)
        go.GetComponent<HealthPickup>().Init(this);

        // 3. Самое важное: спавним в сети, чтобы клиенты её увидели
        go.GetComponent<NetworkObject>().Spawn();
    }
}