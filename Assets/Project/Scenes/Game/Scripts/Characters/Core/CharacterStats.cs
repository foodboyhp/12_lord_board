using System.Collections;
using UnityEngine;

/// <summary>
/// Holds character statistics and handles stat updates based on block matches.
/// </summary>
public class CharacterStats
{
    // Core Stats
    public int MaxHealth;
    public int CurrentHealth;

    public int MaxMana;
    public int CurrentMana;

    public int Attack;
    public int DoubleAttackChance; // % chance for double damage

    public int Stamina;
    public int Coins;
    public int Experience;

    /// <summary>
    /// Apply the effect of a matched block to the character stats.
    /// </summary>
    public void ApplyMatch(ItemBlockType type, int amount)
    {
        switch (type)
        {
            case ItemBlockType.Heart:
                Heal(amount);
                break;
            case ItemBlockType.Mana:
                RestoreMana(amount);
                break;
            case ItemBlockType.Attack:
                IncreaseAttack(amount);
                break;
            case ItemBlockType.DoubleAttack:
                IncreaseDoubleAttackChance(amount);
                break;
            case ItemBlockType.Stamina:
                RestoreStamina(amount);
                break;
            case ItemBlockType.Coin:
                AddCoins(amount);
                break;
            case ItemBlockType.Exp:
                AddExperience(amount);
                break;
        }
    }

    /// <summary>
    /// Reset character's health and mana to max.
    /// </summary>
    public void ResetStats()
    {
        CurrentHealth = MaxHealth;
        CurrentMana = MaxMana;
    }

    /// <summary>
    /// Applies a match-based effect such as healing or damage.
    /// </summary>
    public void ApplyEffect(MatchEffect effect, int matchCount)
    {
        if (effect == null || matchCount <= 0) return;

        int totalDamage = effect.damage * matchCount;
        int totalHeal = effect.heal * matchCount;
        int totalMana = effect.manaRestore * matchCount;
        int totalStamina = effect.staminaRestore * matchCount;
        int totalCoins = effect.coinGain * matchCount;
        int totalXP = effect.xpGain * matchCount;

        // Apply health changes
        CurrentHealth = Mathf.Clamp(CurrentHealth - totalDamage + totalHeal, 0, MaxHealth);

        // Apply mana
        CurrentMana = Mathf.Clamp(CurrentMana + totalMana, 0, MaxMana);

        // Apply stamina
        Stamina += totalStamina;

        // Add coins and XP
        Coins += totalCoins;
        Experience += totalXP;
    }


    #region Stat Modifiers

    private void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
    }

    private void RestoreMana(int amount)
    {
        CurrentMana = Mathf.Min(CurrentMana + amount, MaxMana);
    }

    private void IncreaseAttack(int amount)
    {
        Attack += amount;
    }

    private void IncreaseDoubleAttackChance(int amount)
    {
        DoubleAttackChance = Mathf.Min(DoubleAttackChance + amount, 100);
    }

    private void RestoreStamina(int amount)
    {
        Stamina += amount;
    }

    private void AddCoins(int amount)
    {
        Coins += amount;
    }

    private void AddExperience(int amount)
    {
        Experience += amount;
    }

    #endregion
}
