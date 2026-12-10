using UnityEngine;

public class WaveEnemy : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    private EnemyPool ownerPool;

    public void SetPool(EnemyPool pool)
    {
        ownerPool = pool;
    }

    public void ResetEnemy()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (!gameObject.activeInHierarchy || currentHealth <= 0)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            ownerPool.ReturnEnemy(this);
        }
    }

    public bool BelongsTo(EnemyPool pool)
    {
        return ownerPool == pool;
    }
}
