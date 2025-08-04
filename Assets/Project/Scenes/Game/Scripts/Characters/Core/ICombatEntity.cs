public interface ICombatEntity
{
    void Init();
    void ApplyMatchEffect(ItemBlockType type, int matchCount);
    CharacterStats Stats { get; }
}
