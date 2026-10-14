using UnityEngine;

public class MeleeWeapon : Weapon
{
    public override void Attack()
    {
        Debug.Log("Melee Attack");
        // логика Physics2D.OverLapCircle для поиска врагов
    }
}
