using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] protected float baseDamage = 5f;

    public virtual float GetDamage()
    {
        return baseDamage;
    }
}