using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Match3/ItemBlockListData", fileName = "ItemBlockListData")]
public class ItemBlockListData : ScriptableObject
{
    public List<ItemBlockData> itemBlockListData;

    public ItemBlockData GetItemBlockDataByType(ItemBlockType type)
    {
        foreach (var itemBlockData in itemBlockListData)
        {
            if (itemBlockData.itemBlockType == type)
            {
                return itemBlockData;
            }
        }
        return null; // or throw an exception if not found
    }
}

[Serializable]
public class ItemBlockData
{
    public ItemBlockType itemBlockType;
    public Sprite sprite;
}

public enum ItemBlockType
{
    None,
    Heart,
    Mana,
    Attack,
    DoubleAttack,
    Stamina,
    Coin,
    Exp
}
