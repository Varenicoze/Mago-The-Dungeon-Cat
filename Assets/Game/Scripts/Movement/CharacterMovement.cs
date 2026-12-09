using Game.Scripts.Input;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private InputReader _inputReader;
    Vector2 Direction;
    
    private Rigidbody2D _rb;

    private void Awake()
    {
        _inputReader = FindFirstObjectByType<InputReader>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        Vector2 direction = InputReader.MoveDirection;
        
        if(direction.sqrMagnitude > 1)
            direction.Normalize();
        
        _rb.linearVelocity = direction * _speed;
        
        /*Vector2 velocity = _rb.linearVelocity;
        velocity.x = direction.x * _speed;
        _rb.linearVelocity = velocity;*/
            
        if (direction.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction.x);
            transform.localScale = scale;
        }
    }
}