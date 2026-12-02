
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    public WaveEnemy enemyPrefab;

    private ObjectPool<WaveEnemy> pool;

    void Awake()
    {
        pool = new ObjectPool<WaveEnemy>(
            CreateEnemy,
            ActivateEnemy,
            DeactivateEnemy,
            DestroyEnemy
        );
    }

    WaveEnemy CreateEnemy()
    {
        WaveEnemy enemy = Instantiate(enemyPrefab);
        enemy.SetPool(this);

        Debug.Log("Created enemy: " + enemy.GetInstanceID());

        return enemy;
    }

    void ActivateEnemy(WaveEnemy enemy)
    {
        enemy.ResetEnemy();
        enemy.gameObject.SetActive(true);

        Debug.Log("Activated enemy: " + enemy.GetInstanceID());
    }

    void DeactivateEnemy(WaveEnemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    void DestroyEnemy(WaveEnemy enemy)
    {
        Destroy(enemy.gameObject);
    }

    public WaveEnemy SpawnEnemy(Vector3 position)
    {
        WaveEnemy enemy = pool.Get();
        enemy.transform.position = position;
        return enemy;
    }

    public void ReturnEnemy(WaveEnemy enemy)
    {
        pool.Release(enemy);
    }

    public int ActiveEnemies()
    {
        return pool.CountActive;
    }

    public int AvailableEnemies()
    {
        return pool.CountInactive;
    }

    public void ResetPool()
    {
        WaveEnemy[] enemies = FindObjectsByType<WaveEnemy>(
            FindObjectsSortMode.None
        );

        foreach (WaveEnemy enemy in enemies)
        {
            if (enemy.BelongsTo(this))
            {
                ReturnEnemy(enemy);
            }
        }
    }
}
