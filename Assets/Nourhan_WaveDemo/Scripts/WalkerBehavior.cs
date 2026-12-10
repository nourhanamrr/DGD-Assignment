using UnityEngine;

public class WalkerBehavior : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float attackRange = 1.1f;
    public float attackCooldown = 1f;
    public int damage = 1;

    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttack;

    void OnEnable()
    {
        GameObject target = GameObject.FindWithTag("Player");

        if (target != null)
        {
            player = target.transform;
            playerHealth = target.GetComponent<PlayerHealth>();
        }

        nextAttack = 0f;
    }

    void Update()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        float distance = direction.magnitude;

        if (distance > attackRange)
        {
            transform.position += direction.normalized *
                Mathf.Min(moveSpeed * Time.deltaTime,
                distance - attackRange);

            transform.forward = direction.normalized;
        }
        else if (Time.time >= nextAttack)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                nextAttack = Time.time + attackCooldown;
            }
        }
    }
}
