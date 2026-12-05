using Game.Scripts.Combat;
using UnityEngine;
using System.Collections;
// логика Physics2D.OverLapCircle для поиска врагов
public class MeleeWeapon : Weapon
{
    [Header("Attack Settings")]
    [SerializeField] private float _attackRadius = 1.3f;
    [SerializeField] private float _swingAngle = 90f;
    [SerializeField] private float _swingDuration = 0.15f;
    [SerializeField] private LayerMask _damagebleLayer;
    
    private bool _isAttacking;
    
    public override void Attack()
    {
        if (_isAttacking) return;
        StartCoroutine(SwingRoutine());
        DealDamage();
    }

    private void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _attackRadius, _damagebleLayer);
        //Debug.Log("Sword hit things" + hits.Length);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out IDamagable damagable))
            {//берем урон из ScriptObj/1 урон по умолчанию
                int damage = _weaponData != null ? _weaponData.Damage : 1;
                damagable.TakeDamage(damage);
            }
        }
    }

    private IEnumerator SwingRoutine()
    {
        _isAttacking = true;

        Quaternion startRotate = transform.localRotation;
        Quaternion targetRotate = startRotate * Quaternion.Euler(0f, 0f, -_swingAngle);

        float swing = 0f;
        while (swing < _swingDuration)
        {
            swing += Time.deltaTime;
            transform.localRotation = Quaternion.Lerp(targetRotate, startRotate, swing / _swingDuration);
            yield return null;
        }
        
        swing = 0f;
        while (swing < _swingDuration)
        {
            swing += Time.deltaTime;
            transform.localRotation = Quaternion.Lerp(targetRotate, startRotate, swing / _swingDuration);
            yield return null;
        }

        transform.localRotation = startRotate;
        _isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRadius);
        //Gizmos.DrawSphere(transform.position, _attackRadius);
    }
}
