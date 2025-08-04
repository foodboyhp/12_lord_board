using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalManager : Singleton<GoalManager>
{
    public void OnItemMatched(ItemBlockType type)
    {

    }
    public bool IsGoalComplete()
    {
        return false;
    }
}
