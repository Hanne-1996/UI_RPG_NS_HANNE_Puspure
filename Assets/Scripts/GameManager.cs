using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Player player;
    public Enemy currentEnemy;

    [SerializeField] private Image enemyPreview;
    [SerializeField] private Enemy[] allEnemies;

    [Header("UI")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text playerHPText;

    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private TMP_Text enemyHPText;

    private void Start()
    {
        SetCurrentEnemy();
        RefreshUI();
    }

    public void Fight()
    {
        if (player == null || currentEnemy == null) return;

        player.Attack(currentEnemy);

        EnemyTurn();
        CheckEnemyDeath();

        RefreshUI();
    }

    public void SwordFight()
    {
        if (player == null || currentEnemy == null) return;

        player.SwordAttack(currentEnemy);

        EnemyTurn();
        CheckEnemyDeath();

        RefreshUI();
    }

    public void AxeFight()
    {
        if (player == null || currentEnemy == null) return;

        player.AxeAttack(currentEnemy);

        EnemyTurn();
        CheckEnemyDeath();

        RefreshUI();
    }

    public void HammerFight()
    {
        if (player == null || currentEnemy == null) return;

        player.HammerAttack(currentEnemy);

        EnemyTurn();
        CheckEnemyDeath();

        RefreshUI();
    }

    private void EnemyTurn()
    {
        if (currentEnemy == null || player == null) return;

        if (currentEnemy.Health > 0)
        {
            currentEnemy.Attack(player);
        }
    }

    private void CheckEnemyDeath()
    {
        if (currentEnemy != null && currentEnemy.Health <= 0)
        {
            SetCurrentEnemy();
        }
    }

    public void RefreshUI()
    {
        if (player != null)
        {
            playerNameText.text = player.CharName;
            playerHPText.text = "HP: " + player.Health;
        }

        if (currentEnemy != null)
        {
            enemyNameText.text = currentEnemy.CharName;
            enemyHPText.text = "HP: " + currentEnemy.Health;

            if (enemyPreview != null)
                enemyPreview.sprite = currentEnemy.EnemySprite;
        }
    }
    
    public void HealButton()
    {
        if (player == null) return;

        player.Heal();
        RefreshUI();
    }

    private void SetCurrentEnemy()
    {
        if (allEnemies == null || allEnemies.Length == 0)
        {
            Debug.LogError("No enemies assigned!");
            return;
        }

        int enemyIndex = Random.Range(0, allEnemies.Length);
        currentEnemy = allEnemies[enemyIndex];

        currentEnemy.Reset();

        RefreshUI();
    }
}