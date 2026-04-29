using FishNet.Object;
using UnityEngine;

public class PlayerCamera : NetworkBehaviour
{
    [SerializeField] private Vector3 _offset = new(0f, 5f, -7f);
    private Camera _cam;

    public override void OnStartNetwork()
    {
        // ИСПРАВЛЕНИЕ ОШИБКИ FN0007:
        // Используем base.Owner.IsLocalClient вместо IsOwner
        if (!base.Owner.IsLocalClient)
        {
            enabled = false;
            return;
        }
        _cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (_cam == null) return;
        _cam.transform.position = transform.position + _offset;
        _cam.transform.LookAt(transform.position + Vector3.up);
    }
}