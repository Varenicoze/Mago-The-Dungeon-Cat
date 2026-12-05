using System;
using Game.Scripts.Combat;
using UnityEngine;

namespace Game.Scripts.Projectiles
{
    public class Projectile : MonoBehaviour, IProjectile
    {
        [SerializeField] private float _speed = 15f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private  float _lifeTime = 3f;
        public GameObject GameObject => gameObject;
        private Rigidbody2D _rb;
        private Action<IProjectile> _returnToPool;
        private float _timer;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void SetPoolReleaseAction(Action<IProjectile> returnToPool)
        {
            _returnToPool = returnToPool;
        }
        
        public virtual void Launch(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            _timer = 0f;
            gameObject.SetActive(true);
            
            _rb.linearVelocity = transform.right * _speed;
        }

        /*public void OnSpawned(Transform playerSide)
        {
            float direction = playerSide.lossyScale.x >= 0 ? 1f : -1f;
            
            Vector3 arrowScale = transform.localScale;
            arrowScale.x = Mathf.Abs(arrowScale.x) * direction;
            transform.localScale = arrowScale;
        }*/

        public void Update()
        {
            //transform.Translate(Vector3.right * (_speed * Time.deltaTime));
            
            _timer += Time.deltaTime;
            if (_timer >= _lifeTime)
            {
                ReleaseBackToPool();
            }
        }

        public void SetDamage(int damage)
        {
            _damage = damage;
        }

        protected void ReleaseBackToPool()
        {
            _returnToPool?.Invoke(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {//логика попадания
            if (other.CompareTag("Player") || other.isTrigger) return;
            
            Debug.Log("arrow collided with " + other.name);

            if (other.TryGetComponent(out IDamagable damagable))
            {
                damagable.TakeDamage(_damage);
            }
            
            ReleaseBackToPool();
        }
    }
}