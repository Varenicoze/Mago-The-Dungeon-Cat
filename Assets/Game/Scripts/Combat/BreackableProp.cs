using UnityEngine;

namespace Game.Scripts.Combat
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class BreackableProp : MonoBehaviour, IDamagable
    {
        [Header("Sprites")]
        [SerializeField] private Sprite _intactSprite;
        [SerializeField] private Sprite _brokenSprite;
        
        [Header("Sprites")]
        [SerializeField] private int _health = 1;
        [SerializeField] private bool _disableColliderOnBreak = true;
        
        private SpriteRenderer _spriteRenderer;
        private Collider2D _collider;
        private bool _isBroken;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
            
            if(_collider != null)
                _spriteRenderer.sprite = _intactSprite;
        }

        public void TakeDamage(int damage)
        {
            if(_isBroken) return;
            
            _health -= damage;
            if (_health <= 0)
            {
                Break();
            }
        }

        private void Break()
        {
            _isBroken = true;
            
            if(_brokenSprite != null)
                _spriteRenderer.sprite = _brokenSprite;
            
            if (_disableColliderOnBreak && _collider != null)
                _collider.enabled = false;
        }
    }
}