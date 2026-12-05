using Game.Scripts.Input;
using Game.Scripts;
using UnityEngine;//убрать прямую зависимость, анимацию отделить в отдельный класс?

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    private CharacterMovement _characterMovement;
    
    private float moveInput;

    private void Awake()
    {
        _inputReader = FindFirstObjectByType<InputReader>();
        _characterMovement = GetComponent<CharacterMovement>();
    }

    private void FixedUpdate()
    {
        _characterMovement.Move(_inputReader.MoveDirection);
    }
}