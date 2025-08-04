using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemBlock : MonoBehaviour
{
    [SerializeField] Image m_ItemImage;
    private ItemBlockType m_ItemBlockType;
    public ItemBlockType ItemBlockType => m_ItemBlockType;

    public void Initialize(ItemBlockType type)
    {
        m_ItemBlockType = type;
        m_ItemImage.sprite = SOManager.instance.ItemBlockListData.GetItemBlockDataByType(type).sprite;
    }

    public void OnItemBlockMatched(Character character)
    {
        switch (m_ItemBlockType)
        {
            case ItemBlockType.Heart:
                //give player heart
                break;
            case ItemBlockType.Mana:
                //regen mana
                break;
            case ItemBlockType.Attack:
                //deal attack
                break;
            case ItemBlockType.DoubleAttack:
                //deal attack that give special effect
                break;
            case ItemBlockType.Stamina:
                //regen stamina
                break;
            case ItemBlockType.Coin:
                //give player coin
                break;
            case ItemBlockType.Exp:
                //player gain exp
                break;
        }
    }

    public void PlayMatchAnimation()
    {

    }
}
