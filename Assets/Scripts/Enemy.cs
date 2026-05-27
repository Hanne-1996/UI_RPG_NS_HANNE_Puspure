using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : Character
{
    [SerializeField] private Sprite enemySprite;
    [SerializeField] private float minDamage, maxDamage;

    public Sprite EnemySprite
    {
        get { return enemySprite; }
    }

    public override void Attack(Character toHit)
    {
        float damage = Random.Range(minDamage, maxDamage);
        toHit.GetHit(damage);
        //throw new system.NotImplementedException();
        Debug.Log(CharName + "ATTACKS THE PLAYER!");
    }

    private void OnEnable()
    {
        Reset();
    }

    public void Reset()
    {
        Health = maxHealth;
    }
}
