using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SOManager : Singleton<SOManager>
{
    [SerializeField] private ItemBlockListData m_ItemBlockListData;
    public ItemBlockListData ItemBlockListData => m_ItemBlockListData;
    [SerializeField] private LevelListData m_LevelListData;
    public LevelListData LevelListData => m_LevelListData;
}
