using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, ICombatEntity
{
    [SerializeField] private CharacterData m_PlayerData;
    private CharacterStats stats;

    public void Init()
    {
        //stats = new CharacterStats(playerData.maxHealth);
    }

    public void ApplyMatchEffect(ItemBlockType type, int matchCount)
    {
        MatchEffect effect = m_PlayerData.GetEffect(type);
        stats.ApplyEffect(effect, matchCount);
    }

    public CharacterStats Stats => stats;
}
