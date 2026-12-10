using UnityEngine;
using System.Collections;

public class LungerBehavior : MonoBehaviour
{
    public float moveSpeed = 2.2f;
    public float attackRange = 2f;
    public float warningTime = 0.5f;
    public float lungeDistance = 1.5f;
    public float lungeSpeed = 8f;
    public float recoveryTime = 1f;
    public int damage = 1;

    private Transform player;
    private PlayerHealth playerHealth;
    private bool attacking;
    private Renderer enemyRenderer;
    private Color originalColor;

    void Awake()
    {
        enemyRenderer = GetComponentInChildren<Renderer>();

        if (enemyRenderer != null)
            originalColor = enemyRenderer.material.color;
    }

    void OnEnable()
    {
        GameObject target = GameObject.FindWithTag("Player");

        player = target != null ? target.transform : null;
        playerHealth = target != null
            ? target.GetComponent<PlayerHealth>() : null;

        attacking = false;

        if (enemyRenderer != null)
            enemyRenderer.material.color = originalColor;
    }

    void Update()
    {
        if (player == null || attacking)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.magnitude > attackRange)
        {
            transform.position += direction.normalized *
                moveSpeed * Time.deltaTime;

            transform.forward = direction.normalized;
        }
        else
        {
            StartCoroutine(LungeAttack());
        }
    }

    IEnumerator LungeAttack()
    {
        attacking = true;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        direction.Normalize();

        if (enemyRenderer != null)
            enemyRenderer.material.color = Color.red;

        yield return new WaitForSeconds(warningTime);

        float travelled = 0f;
        bool hitPlayer = false;

        while (travelled < lungeDistance)
        {
            float step = Mathf.Min(
                lungeSpeed * Time.deltaTime,
                lungeDistance - travelled
            );

            transform.position += direction * step;
            travelled += step;

            Vector3 distance = player.position - transform.position;
            distance.y = 0;

            if (!hitPlayer && distance.magnitude <= 1f)
            {
                if (playerHealth != null)
                    playerHealth.TakeDamage(damage);

                hitPlayer = true;
            }

            yield return null;
        }

        if (enemyRenderer != null)
            enemyRenderer.material.color = originalColor;

        yield return new WaitForSeconds(recoveryTime);

        attacking = false;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        attacking = false;

        if (enemyRenderer != null)
            enemyRenderer.material.color = originalColor;
    }
}
