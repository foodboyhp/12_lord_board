using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Equipment", menuName = "Characters/Equipment")]
public class Equipment : ScriptableObject
{
    public int bonusAttack;
    public int bonusDefense;
    public int bonusHP;

    public int GetTotalAttack(int baseAttack) => baseAttack + bonusAttack;
    public int GetTotalDefense(int baseDefense) => baseDefense + bonusDefense;
    public int GetTotalHP(int baseHP) => baseHP + bonusHP;
}
