using FishNet.Object;
using UnityEngine;

public class PlayerCamera3rdPerson : NetworkBehaviour
{
    [Header("Настройки обзора")]
    [SerializeField] private float _sensitivity = 2f;
    [SerializeField] private float _distance = 5f; // Расстояние от камеры до мышки
    [SerializeField] private float _minPitch = -20f; // Ограничение наклона вниз
    [SerializeField] private float _maxPitch = 60f;  // Ограничение наклона вверх

    private Transform _pivot;
    private Camera _cam;
    private float _pitch; // Текущий наклон вверх/вниз
    private float _yaw;   // Текущий поворот влево/вправо

    public override void OnStartNetwork()
    {
        // Камера работает только для нашего игрока
        if (!base.Owner.IsLocalClient)
        {
            enabled = false;
            return;
        }

        _cam = Camera.main;
        _pivot = transform.Find("CameraPivot"); // Находим нашу точку

        // Скрываем курсор мышки, чтобы он не бегал по экрану
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (_cam == null || _pivot == null) return;

        // 1. Считываем движение мышки
        float mouseX = Input.GetAxis("Mouse X") * _sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _sensitivity;

        _yaw += mouseX;
        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch); // Ограничиваем наклон

        // 2. Вращаем персонажа влево-вправо (Yaw)
        // Это важно: мы крутим всё тело игрока вслед за мышкой
        transform.rotation = Quaternion.Euler(0, _yaw, 0);

        // 3. Рассчитываем позицию камеры "за спиной"
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 position = _pivot.position - (rotation * Vector3.forward * _distance);

        // 4. Применяем к камере
        _cam.transform.position = position;
        _cam.transform.LookAt(_pivot.position + Vector3.up * 0.5f);
    }
}