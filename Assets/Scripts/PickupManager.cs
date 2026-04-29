using FishNet;
using UnityEngine;
using System.Collections;

public class PickupManager : MonoBehaviour
{
    [SerializeField] private GameObject _healthPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _delay = 10f;

    private void Start()
    {
        StartCoroutine(WaitForServer());
    }

    private IEnumerator WaitForServer()
    {
        while (!InstanceFinder.ServerManager.Started) yield return new WaitForSeconds(1);

        foreach (var p in _spawnPoints) SpawnPickup(p.position);
    }

    public void OnPickedUp(Vector3 pos) => StartCoroutine(RespawnRoutine(pos));

    private IEnumerator RespawnRoutine(Vector3 pos)
    {
        yield return new WaitForSeconds(_delay);
        SpawnPickup(pos);
    }

    private void SpawnPickup(Vector3 pos)
    {
        var go = Instantiate(_healthPrefab, pos, Quaternion.identity);
        go.GetComponent<HealthPickup>().Init(this);
        InstanceFinder.ServerManager.Spawn(go);
    }
}