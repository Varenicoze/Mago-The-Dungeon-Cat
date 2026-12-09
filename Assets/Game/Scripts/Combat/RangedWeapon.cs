using Game.Scripts.Pool;
using Game.Scripts.Projectiles;
using UnityEngine;
using UnityEngine.InputSystem;

public class RangedWeapon : Weapon
{
    [SerializeField] private Transform _firePoint;
    private IObjectPool<IProjectile> _projectilePool;
    private Camera _mainCamera;

    private void Start()
    {
        _projectilePool = FindFirstObjectByType<ProjectilePool>();
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (transform.parent is null) return;
        
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = _mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;
        
        Vector2 direction = (mouseWorldPos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        
        float parentSignX = Mathf.Sign(transform.parent.lossyScale.x);
        
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * parentSignX;
        
        scale.y = Mathf.Abs(angle) > 90f ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        
        transform.localScale = scale;
    }

    public override void Attack()
    {
        //if (_projectilePool == null || _firePoint == null) return;
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = _mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;
        
        Vector2 direction = (mouseWorldPos - _firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion shootRotation = Quaternion.Euler(0f, 0f, angle);
        
        IProjectile projectile = _projectilePool.Get();
        projectile.Launch(_firePoint.position, _firePoint.rotation);
        
        if (projectile is Projectile proj)
        {
            proj.SetDamage(_weaponData.Damage);
        }
    }
}