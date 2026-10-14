using Game.Scripts.Player;
using UnityEngine;

public class GroundChecker : MonoBehaviour, IGroundChecker // проверку земли выносим, ибо solid
{
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask _groundLayer;
    
    public bool IsGrounded => Physics2D.OverlapCircle(
        _groundCheck.position, _groundCheckDistance, _groundLayer);

    private void OnDrawGizmos()
    {
        if (_groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckDistance);
        }
    }
}