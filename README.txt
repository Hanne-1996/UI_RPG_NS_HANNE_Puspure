Realizētās lietas:
Healing 3x vienā spēle.
3 ieroči.
Dažādi pretinieki ar atšķirīgiem uzbrukumiem.

Bāzes klase Character:
Izmanto:
Player un Enemy.

Bāzes klase Weapon izmanto:
ChargeAttack
Wepon
Axe

Getter un setter izmantots:
Character Health funkcijā.

Override izmantots:
Wepon
Enemy
Axe
ChargeWepon

Overload metode:
Character.cs
public void GetHit(float damage)
{
    Health = Health - damage;
}

public void GetHit(Weapon weapon)
{
    health = health - weapon.GetDamage();
}

Abstrakta Metode:
Character.cs
public abstract void Attack(Character toHit);

Parastā metode:
Player.cs
public void Heal()
{
    health = Mathf.Min(maxHealth, health + 2f);
}