using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/EnemyListData")]

public class EnemyListData : ScriptableObject
{
    public List<CharacterData> m_EnemyListData = new List<CharacterData>();
}
