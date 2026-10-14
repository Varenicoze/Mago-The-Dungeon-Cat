using Game.Scripts.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoverCharacter : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    //[SerializeField] private float _jumpForce = 5f;
    
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 direction)
    {
        _rb.linearVelocity = direction * _speed;
        //_rb.linearVelocity = new Vector2(direction.x * _speed, _rb.linearVelocity.y);
    }

    /*public void Jump()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
    }*/
}