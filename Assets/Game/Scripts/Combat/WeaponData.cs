using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Items/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string WeaponName;
    public int Damage;
    public GameObject Prefab; // MeleeWeapon/RangeWeapon script must be on this prefab
    public Sprite Icon;
}