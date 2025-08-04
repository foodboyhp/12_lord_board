using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Match3/LevelData")]
public class LevelListData : ScriptableObject
{
    public List<LevelData> levelListData;
}

[Serializable]
public class LevelData
{
    public MapData mapData;
    public int moveLimit;
    //public MatchGoal[] goals;
}

[Serializable]
public class MapData
{
    public int width;
    public int height;
    //obstacle, ...
}
