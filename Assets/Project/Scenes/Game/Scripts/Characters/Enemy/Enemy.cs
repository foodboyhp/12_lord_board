using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, ICombatEntity
{
    [SerializeField] private CharacterData m_EnemyData;
    private CharacterStats stats;

    public void Init()
    {
        //stats = new CharacterStats(enemyData.maxHealth);
    }

    public void ApplyMatchEffect(ItemBlockType type, int matchCount)
    {
        MatchEffect effect = m_EnemyData.GetEffect(type);
        stats.ApplyEffect(effect, matchCount);
    }

    public CharacterStats Stats => stats;
}
