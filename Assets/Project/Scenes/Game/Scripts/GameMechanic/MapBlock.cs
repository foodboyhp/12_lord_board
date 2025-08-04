using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class MapBlock : MonoBehaviour
{
    public Vector2Int position;
    [SerializeField, ReadOnly] private Map m_MapParent;
    private ItemBlock m_LinkedItemBlock;
    public ItemBlock LinkedItemBlock => m_LinkedItemBlock;

    public void OnMapBlockTouched()
    {
        m_MapParent.SetTargetingMapBlock(this);
    }

    public void SetMapParent(Map map)
    {
        m_MapParent = map;
    }

    public void SetLinkedItemBlock(ItemBlock block)
    {
        m_LinkedItemBlock = block;
        if (m_LinkedItemBlock == null)
        {
            return;
        }
        m_LinkedItemBlock.transform.SetParent(transform);
        m_LinkedItemBlock.transform.localPosition = Vector3.zero; // Reset position to center of MapBlock
        m_LinkedItemBlock.transform.localScale = Vector3.one; // Reset scale to default
        m_LinkedItemBlock.transform.localRotation = Quaternion.identity; // Reset rotation to default

    }
}
