using Game.Scripts.Pool;
using Game.Scripts.Projectiles;
using UnityEngine;

public class RangedWeapon : MonoBehaviour
{
    [SerializeField] private Transform _firePoint;
    
    private IObjectPool<IProjectile> _projectilePool;

    private void Start()
    {// BAD
        _projectilePool = FindFirstObjectByType<ProjectilePool>();
    }

    private void Shoot()
    {
        IProjectile projectile = _projectilePool.Get();
        projectile.Launch(_firePoint.position, _firePoint.rotation);
    }
}