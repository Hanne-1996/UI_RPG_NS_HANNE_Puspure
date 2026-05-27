public class ChargeWepon : Weapon
{
    public override float GetDamage()
    {
        return baseDamage * 2f;
    }
}