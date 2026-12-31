using UnityEngine;

[CreateAssetMenu(fileName = "NewPotion", menuName = "Scriptable Objects/Items/Potion")]
public class Potion : Item
{
    [Header("Potion Data")]
    public int healAmount;

    public override void Use(CombatUnit user, CombatUnit target, System.Action onActionComplete)
    {
        user.Heal(DiceRoller.Roll(1, healAmount));
        
        onActionComplete?.Invoke();
    }
}
