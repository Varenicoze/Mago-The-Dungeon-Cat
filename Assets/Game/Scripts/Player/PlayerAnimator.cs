using Game.Scripts.Input;
using UnityEngine;

namespace Game.Scripts.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        private Animator _animator;
        
        private static readonly int MoveHash = Animator.StringToHash("Move");
        private static readonly int AttackHash = Animator.StringToHash("Attack");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            InputReader.OnAttack += HandleAttack;
        }

        private void OnDisable()
        {
            InputReader.OnAttack -= HandleAttack;
        }

        private void Update()
        {
            _animator.SetFloat(MoveHash, InputReader.MoveDirection.sqrMagnitude);
        }

        private void HandleAttack()
        {
            _animator.SetTrigger(AttackHash);
        }
    }
}