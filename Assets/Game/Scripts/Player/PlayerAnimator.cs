using Game.Scripts.Input;
using UnityEngine;

namespace Game.Scripts.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        private Animator _animator;
        private CharacterMovement _characterMovement;
        private InputReader _inputReader;
        
        public CharacterMovement CharacterMovement;
        public InputReader InputReader;
        
        private float moveInput;

        private void Awake()
        {
            _inputReader = FindFirstObjectByType<InputReader>();
            _animator = GetComponent<Animator>();
        }
        
        private void Update()
        {
            _animator.SetFloat("Move", _inputReader.MoveDirection.sqrMagnitude);//Mathf.Abs(velocity.x));//, _inputReader.Direction.sqrMagnitude));
            
            if (_inputReader.IsAttackRequested)
            {
                _animator.SetTrigger("Attack");
            }
        }
    }
}