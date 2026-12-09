using System;
using Game.Scripts.Input;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterMovement _characterMovement;
    private WeaponInventory _weaponInventory;

    private void Awake()
    {
        _characterMovement = GetComponent<CharacterMovement>();
        _weaponInventory = GetComponent<WeaponInventory>();
    }

    private void FixedUpdate()
    {
        _characterMovement.Move();
    }

    private void OnEnable()
    {
        InputReader.OnAttack += HandleAttack;
        InputReader.OnNextWeapon += HandleNextWeapon;
        InputReader.OnPreviousWeapon += HandlePreviousWeapon;
    }
    
    private void OnDisable()
    {
        InputReader.OnAttack -= HandleAttack;
        InputReader.OnNextWeapon -= HandleNextWeapon;
        InputReader.OnPreviousWeapon -= HandlePreviousWeapon;
    }
    
    private void HandleAttack()
    {
        if (_weaponInventory != null && _weaponInventory.CurrentActiveWeapon != null)
        {
            _weaponInventory.CurrentActiveWeapon.Attack();
        }
    }

    private void HandleNextWeapon()
    {
        _weaponInventory?.SwitchWeapon(1);
    }
    
    private void HandlePreviousWeapon()
    {
        _weaponInventory?.SwitchWeapon(-1);
    }
}