using Game.Scripts.Projectiles;
using UnityEngine.Pool;
using UnityEngine;

namespace Game.Scripts.Pool
{
    public class ProjectilePool : MonoBehaviour, IObjectPool<IProjectile>
    {
        [SerializeField] private Projectile _projectilePrefab;
        [SerializeField] private int _prewarmCount = 20;
        [SerializeField] private int _maxSize = 100;
    
        private ObjectPool<IProjectile> _pool;

        private void Awake()
        {
            _pool = new ObjectPool<IProjectile>(
                createFunc: CreateProjectile,
                actionOnGet: projectile => projectile.GameObject.SetActive(true),
                actionOnRelease: projectile => projectile.GameObject.SetActive(false),
                actionOnDestroy: projectile => Destroy(projectile.GameObject),
                collectionCheck: false,
                defaultCapacity: _prewarmCount,
                maxSize: _maxSize
            );
        }

        private IProjectile CreateProjectile()
        {
            Projectile instance = Instantiate(_projectilePrefab, transform);
            IProjectile projectile = instance.GetComponent<IProjectile>();
            //передаем снаряду метод возврата в этот пул
            projectile.SetPoolReleaseAction(Release);
            return projectile;
        }
        
        public IProjectile Get() => _pool.Get();
        
        public void Release(IProjectile projectile) => _pool.Release(projectile);
    }
}