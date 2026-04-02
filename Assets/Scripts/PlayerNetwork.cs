using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    // Ник должен быть виден всем клиентам, но менять его может только сервер.
    public NetworkVariable<FixedString32Bytes> Nickname = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // HP тоже читает каждый клиент, но изменяется только на сервере.
    public NetworkVariable<int> HP = new(
        100,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        // 1. Позицию теперь назначает только СЕРВЕР (IsServer)
        // Когда на сервере (у Хоста) спавнится любой игрок, сервер его отодвигает.
        // Благодаря компоненту Network Transform эта позиция улетит всем клиентам.
        if (IsServer)
        {
            transform.position = new Vector3(OwnerClientId * 2.0f, 0, 0);
        }

        // 2. А ник по-прежнему отправляет только ВЛАДЕЛЕЦ (IsOwner)
        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        // Сервер нормализует ник и записывает итоговое значение в NetworkVariable.
        string safeValue = string.IsNullOrWhiteSpace(nickname) ?
            $"Player_{OwnerClientId}" : nickname.Trim();

        Nickname.Value = safeValue;
    }
}