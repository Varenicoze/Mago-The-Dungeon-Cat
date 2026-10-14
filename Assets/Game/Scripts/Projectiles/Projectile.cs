using System;
using UnityEngine;

namespace Game.Scripts.Projectiles
{
    public class Projectile : MonoBehaviour, IProjectile
    {
        public GameObject GameObject => gameObject;
        private Action<IProjectile> _returnToPool;

        public void SetPoolReleaseAction(Action<IProjectile> returnToPool)
        {
            _returnToPool = returnToPool;
        }

        public virtual void Launch(Vector3 position, Quaternion rotation)
        {
            transform.position = position;
            transform.rotation = rotation;
            gameObject.SetActive(true);
        }

        protected void ReleaseBackToPool()
        {
            _returnToPool?.Invoke(this);
        }

        private void OnCollisionEnter(Collision collision)
        {//логика попадания
            ReleaseBackToPool();
        }
    }
}