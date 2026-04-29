//using Unity.Netcode;
//using UnityEngine;

//[RequireComponent(typeof(CharacterController))]
//public class PlayerMovement : NetworkBehaviour
//{
//    [SerializeField] private float _speed = 5f;
//    [SerializeField] private float _gravity = -9.81f;

//    private CharacterController _cc;
//    private PlayerNetwork _playerNetwork; // Ссылка на данные игрока
//    private Vector2 _currentInput;        // Ввод (WASD), который сервер запомнит
//    private float _verticalVelocity;

//    private void Awake()
//    {
//        _cc = GetComponent<CharacterController>();
//        _playerNetwork = GetComponent<PlayerNetwork>();
//    }

//    private void Update()
//    {
//        // 1. КЛИЕНТ: только считывает кнопки и отправляет их серверу
//        if (IsOwner)
//        {
//            // Если мы мертвы — обнуляем ввод, чтобы персонаж не бежал по инерции
//            if (!_playerNetwork.IsAlive.Value)
//            {
//                UpdateInputServerRpc(Vector2.zero);
//            }
//            else
//            {
//                float h = Input.GetAxis("Horizontal");
//                float v = Input.GetAxis("Vertical");
//                UpdateInputServerRpc(new Vector2(h, v));
//            }
//        }

//        // 2. СЕРВЕР: Двигает персонажа в своем цикле Update
//        if (IsServer)
//        {
//            MoveCharacter();
//        }
//    }

//    [ServerRpc]
//    private void UpdateInputServerRpc(Vector2 input)
//    {
//        // Сервер запоминает, что нажал клиент
//        _currentInput = input;
//    }

//    private void MoveCharacter()
//    {
//        // Проверка: сервер не двигает мертвых
//        if (!_playerNetwork.IsAlive.Value) return;

//        // Рассчитываем вектор движения
//        Vector3 move = new Vector3(_currentInput.x, 0f, _currentInput.y).normalized * _speed;

//        // Гравитация
//        _verticalVelocity += _gravity * Time.deltaTime;
//        move.y = _verticalVelocity;

//        // Физическое перемещение на стороне сервера
//        _cc.Move(move * Time.deltaTime);

//        if (_cc.isGrounded) _verticalVelocity = 0f;
//    }
//}