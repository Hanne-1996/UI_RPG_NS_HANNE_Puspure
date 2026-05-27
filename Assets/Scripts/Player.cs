using UnityEngine;

public class Player : Character
{
    [Header("Damage values")]
    [SerializeField] private float swordDamage = 3f;
    [SerializeField] private float axeDamage = 5f;
    [SerializeField] private float hammerDamage = 8f;

    [Header("Heal")]
    [SerializeField] private int maxHeals = 3;
    private int healCount = 0;

    public override void Attack(Character toHit)
    {
        if (toHit == null) return;
        toHit.GetHit(swordDamage);
    }

    public void SwordAttack(Character toHit)
    {
        if (toHit == null) return;
        toHit.GetHit(swordDamage);
    }

    public void AxeAttack(Character toHit)
    {
        if (toHit == null) return;
        toHit.GetHit(axeDamage);
    }

    public void HammerAttack(Character toHit)
    {
        if (toHit == null) return;
        toHit.GetHit(hammerDamage);
    }

    public void Heal()
    {
        if (healCount >= maxHeals)
        {
            Debug.Log("No heals left!");
            return;
        }

        health = Mathf.Min(maxHealth, health + 2f);
        healCount++;

        Debug.Log("Healed! HP: " + health + " | Used: " + healCount + "/" + maxHeals);
    }
}