using UnityEngine;

public class WeaponController  : MonoBehaviour
{
    private Weapon _weapon;
    private float _nextFight;

    private void OnEnable()
    {
        _weapon.OnFight += Fight;
    }

    private void OnDisable()
    {
        _weapon.OnFight -= Fight;
    }

    private void Fight(Transform target, GameObject bullet)
    {
        Instantiate(bullet, target.position, target.rotation);
    }
}