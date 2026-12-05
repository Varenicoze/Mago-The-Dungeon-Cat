using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Input
{
    public class InputReader : MonoBehaviour, IInputReader
    {
        private InputSystemActionsAsset _actions;
    
        public Vector2 MoveDirection { get; private set; }
        public bool IsJumpRequested { get; private set; }
        public bool IsAttackRequested { get; private set; }
        public bool IsNextRequested { get; private set; }
        public bool IsPreviousRequested { get; private set; }

        private void Awake()
        {
            _actions = new InputSystemActionsAsset();
        }

        private void OnEnable()
        {
            _actions.Enable();
            
            _actions.Player.Move.performed += ctx => MoveDirection = ctx.ReadValue<Vector2>();
            _actions.Player.Move.canceled += ctx => MoveDirection = Vector2.zero;

            _actions.Player.Attack.performed += ctx => IsAttackRequested = true;
            _actions.Player.Attack.canceled += ctx => IsAttackRequested = false;
            
            _actions.Player.Next.performed += ctx => IsNextRequested = true;
            _actions.Player.Next.canceled += ctx => IsNextRequested = false;
            
            _actions.Player.Previous.performed += ctx => IsPreviousRequested = true;
            _actions.Player.Previous.canceled += ctx => IsPreviousRequested = false;
        }

        
        
        public void ResetNextRequest() => IsNextRequested = false;
        public void ResetPreviousRequest() => IsPreviousRequested = false;

        public void ResetJumpRequest() // метод для сброса флага прыжка после его обработки
        {
            IsJumpRequested = false;
        }
        
        public void ResetAttackRequested()
        {
            IsAttackRequested = false;
        }

        private void OnMovePerformed(InputAction.CallbackContext ctx)
        {
            MoveDirection = ctx.ReadValue<Vector2>();
        }

        private void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            MoveDirection = Vector2.zero;
        }

        public void ConsumeAttackInput()
        {
            IsAttackRequested = false;
        }
        
        private void OnDisable()
        {
            _actions.Disable();
        }
    }
}