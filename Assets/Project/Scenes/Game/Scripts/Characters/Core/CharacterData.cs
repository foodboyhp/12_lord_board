using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Base Stats")]
    public int maxHealth;
    public int maxMana;
    public int baseAttack;
    public int baseDoubleAttackChance; // percent
    public int baseStamina;

    [Header("Starting Resources")]
    public int startingCoins;
    public int startingExperience;

    [Header("Match Effects")]
    public MatchEffect[] matchEffects;

    // Optional: cached lookup for match effects
    private Dictionary<ItemBlockType, MatchEffect> _effectLookup;

    /// <summary>
    /// Get the effect associated with a specific ItemBlockType.
    /// </summary>
    public MatchEffect GetEffect(ItemBlockType type)
    {
        if (matchEffects == null || matchEffects.Length == 0)
            return null;

        if (_effectLookup == null)
        {
            _effectLookup = new Dictionary<ItemBlockType, MatchEffect>();
            foreach (var effect in matchEffects)
            {
                if (!_effectLookup.ContainsKey(effect.type))
                    _effectLookup.Add(effect.type, effect);
            }
        }

        _effectLookup.TryGetValue(type, out MatchEffect result);
        return result;
    }
}
