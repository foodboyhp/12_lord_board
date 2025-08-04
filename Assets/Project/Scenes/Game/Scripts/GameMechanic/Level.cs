using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    private Enemy m_Enemy;
    private int m_NumOfRound;

    private Map m_Map;
    public Map Map
    {
        get
        {
            return m_Map;
        }
    }

}
