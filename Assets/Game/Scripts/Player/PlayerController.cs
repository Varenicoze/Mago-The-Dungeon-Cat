using Game.Scripts.Input;
using Game.Scripts.Player;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputReader _inputReader;
    //private IGroundChecker _groundChecker;
    private MoverCharacter _moverCharacter;

    [SerializeField] private Animator _animator;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        //_groundChecker = GetComponent<GroundChecker>();
        _moverCharacter = GetComponent<MoverCharacter>();
    }

    private void Update()
    {
        if (_animator != null)
        {
            _animator.SetFloat("Speed", Mathf.Abs(_inputReader.Direction.sqrMagnitude));
            //_animator.SetBool("IsGrounded", _groundChecker.IsGrounded);
        }
    }

    private void FixedUpdate()
    {
        _moverCharacter.Move(_inputReader.Direction);

        /*if (_inputReader.IsJumpRequested && _groundChecker.IsGrounded)
        {
            _moverCharacter.Jump();
            
            /*if (_inputReader is UnityInputReader unityInput)
            {
                unityInputReader.ResetJumpReqest();
            }#1#
        }*/
    }
}