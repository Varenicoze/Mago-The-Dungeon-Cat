using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Input
{
    public class InputReader : MonoBehaviour
    {
        //private static InputActionAsset _actions;
        public static event Action OnAttack;
        public static event Action OnNextWeapon;
        public static event Action OnPreviousWeapon;
        
        private PlayerInput _playerInput;
        private InputAction _moveAction;
        private InputAction _attackAction;
        private InputAction _nextAction;
        private InputAction _previousAction;

        public static Vector2 MoveDirection { get; private set; }

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
            _moveAction = _playerInput.actions.FindActionMap("Player")["Move"];
            _attackAction = _playerInput.actions.FindActionMap("Player")["Attack"];
            _nextAction = _playerInput.actions.FindActionMap("Player")["Next"];
            _previousAction = _playerInput.actions.FindActionMap("Player")["Previous"];
        }

        private void OnEnable()
        {
            _moveAction.performed += OnMovePerformed;
            _moveAction.canceled += OnMoveCanceled;
            _attackAction.performed += OnAttackHandle;
            
            _nextAction.performed += OnNextHandle;
            _previousAction.performed += OnPreviousHandle;
        }
        
        private void OnDisable()
        {
            _moveAction.performed -= OnMovePerformed;
            _moveAction.canceled -= OnMoveCanceled;
            _attackAction.performed -= OnAttackHandle;
            
            _nextAction.performed -= OnNextHandle;
            _previousAction.performed -= OnPreviousHandle;
        }

        public void OnNextHandle(InputAction.CallbackContext ctx) => OnNextWeapon?.Invoke();
        public void OnPreviousHandle(InputAction.CallbackContext ctx) => OnPreviousWeapon?.Invoke();
        
        private void OnAttackHandle(InputAction.CallbackContext obj) => OnAttack?.Invoke();
        private void OnMovePerformed(InputAction.CallbackContext ctx)
        {
            MoveDirection = ctx.ReadValue<Vector2>();
        }
        
        private void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            MoveDirection = Vector2.zero;
        }
        
        /*private InputSystemActionsAsset _actions;
    
        public Vector2 MoveDirection { get; private set; }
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
        }*/
    }
}