using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct LootDrop
{
    public WeaponData Item;
    [Range(0, 100)] public int DropRate; //чем выше число, тем чаще выпадает
}

[CreateAssetMenu(fileName = "NewLootTable", menuName = "Items/Loot Table")]
public class LootTable : ScriptableObject
{
    public List<LootDrop> LootDrops;

    public WeaponData GetRandomItem()
    {
        int totalRate = 0;
        foreach (var drop in LootDrops) totalRate += drop.DropRate;
        
        int randomValue = UnityEngine.Random.Range(0, totalRate);
        int rateSum = 0;

        foreach (var drop in LootDrops)
        {
            rateSum += drop.DropRate;
            if (randomValue <= rateSum)
            {
                return drop.Item;
            }
        }
        return null;
    }
}