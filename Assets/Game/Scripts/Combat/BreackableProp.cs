using UnityEngine;

namespace Game.Scripts.Combat
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class BreackableProp : MonoBehaviour, IDamagable
    {
        [Header("Sprites")]
        [SerializeField] private Sprite _intactSprite;
        [SerializeField] private Sprite _aBitBrokenSprite;
        [SerializeField] private Sprite _quiteBrokenSprite;
        [SerializeField] private Sprite _brokenSprite;
        
        [Header("Sprites")]
        [SerializeField] private int _health = 3;
        [SerializeField] private bool _disableColliderOnBreak = true;
        
        private SpriteRenderer _spriteRenderer;
        private Collider2D _collider;
        private int _maxHealth;
        private bool _breaking1;
        private bool _breaking2;
        private bool _isBroken;

        private void Awake()
        {
            _maxHealth = _health;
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
                return;
            }
            
            float healthPercent = (float)_health / _maxHealth;//float обязат, иначе всегда 0
            //(бо C# разделит целые числа нацело и всегда будет 0)
            if (healthPercent <= 0.35f)//<= 35 HP(quiteBroken)
            {
                _breaking2 = true;
                if(_quiteBrokenSprite != null)
                    _spriteRenderer.sprite = _quiteBrokenSprite;
            }
            else if (healthPercent < 1f) //<100%, >35(aBitBroken)
            {
                _breaking1 = true;
                if(_aBitBrokenSprite != null)
                    _spriteRenderer.sprite = _aBitBrokenSprite;
            }
        }

        private void Break()
        {
            _isBroken = true;
            
            if(_brokenSprite is not null)
                _spriteRenderer.sprite = _brokenSprite;
            
            if (_disableColliderOnBreak && _collider is not null)
                _collider.enabled = false;
        }
    }
}