using UnityEngine;

public abstract class Character : MonoBehaviour
{
 [SerializeField] private string charName;
 [SerializeField] internal float maxHealth = 10;
 [SerializeField]protected float health;

 public string CharName
 {
  get { return charName; }
 }

 public float Health
 {
  get { return health; }
  set { health = Mathf.Max(0, value);}
 }
 
 private void Awake()
 {
  Health = maxHealth;
 }

 public abstract void Attack(Character toHit);

 private void Start()
 {
  health = maxHealth;
 }

 public void GetHit(float damage)
 {
  Health = Health -  damage;
  Debug.Log(charName + "Got hit by " + damage + "!Health: " + health);
 }

 public void GetHit(Weapon weapon)
 {
  health = health - weapon.GetDamage();
  Debug.Log(charName + "Got hit by "+ weapon.name + "!Health: " + health);

 }
}
