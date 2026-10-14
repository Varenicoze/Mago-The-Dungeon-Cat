using System;
using Game.Scripts.Combat;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected WeaponData _weaponData;

    public abstract void Attack();
    public event Action<Transform, GameObject> OnFight;
}