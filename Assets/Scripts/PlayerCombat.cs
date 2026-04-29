//using Unity.Netcode;
//using UnityEngine;

//public class PlayerCombat : NetworkBehaviour
//{
//    [SerializeField] private PlayerNetwork _playerNetwork;

//    [SerializeField] private int _damage = 10;

//    void Update()
//    {
//        if (!IsOwner) return;

//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            FindAndAttackTarget();
//        }
//    }

//    private void FindAndAttackTarget()
//    {
//        PlayerNetwork[] allPlayers = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None);

//        foreach (var potentialTarget in allPlayers)
//        {
//            if (potentialTarget != _playerNetwork)
//            {
//                TryAttack(potentialTarget);
//                break;
//            }
//        }
//    }

//    public void TryAttack(PlayerNetwork target)
//    {
//        if (!IsOwner || target == null) return;

//        DealDamageServerRpc(target.NetworkObjectId, _damage);
//    }

//    [ServerRpc]
//    private void DealDamageServerRpc(ulong targetObjectId, int damage)
//    {

//        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
//            return;


//        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();


//        if (targetPlayer == null || targetPlayer == _playerNetwork)
//            return;


//        int nextHp = Mathf.Max(0, targetPlayer.HP.Value - damage);


//        targetPlayer.HP.Value = nextHp;
//    }
//}