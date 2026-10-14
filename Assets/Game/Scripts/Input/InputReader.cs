using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Input
{
    public class InputReader : MonoBehaviour, IInputReader
    {
        private InputSystem_Actions _inputActions;
    
        public Vector2 Direction { get; private set; }
        public bool IsJumpRequested { get; private set; }
        public bool IsAttackRequested { get; private set; }
        public bool IsNextRequested { get; private set; }
        public bool IsPreviousRequested { get; private set; }

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();
            
            _inputActions.Player.Move.performed += ctx => Direction = ctx.ReadValue<Vector2>();
            _inputActions.Player.Move.canceled += ctx => Direction = Vector2.zero;
        
            _inputActions.Player.Jump.performed += ctx => IsJumpRequested = true;
            _inputActions.Player.Jump.canceled += ctx => IsJumpRequested = false;

            _inputActions.Player.Attack.performed += ctx => IsAttackRequested = true;
            _inputActions.Player.Attack.canceled += ctx => IsAttackRequested = false;
            
            _inputActions.Player.Next.performed += ctx => IsNextRequested = true;
            _inputActions.Player.Next.canceled += ctx => IsNextRequested = false;
            
            _inputActions.Player.Previous.performed += ctx => IsPreviousRequested = true;
            _inputActions.Player.Previous.canceled += ctx => IsPreviousRequested = false;
        }

        private void OnDisable()
        {
            _inputActions.Disable();
        }
        
        public void ResetNextRequest() => IsNextRequested = false;
        public void ResetPreviousRequest() => IsPreviousRequested = false;

        public void ResetJumpRequest() // метод для сброса флага прыжка после его обработки
        {
            IsJumpRequested = false;
        }
    }
}//PlayerInputActions