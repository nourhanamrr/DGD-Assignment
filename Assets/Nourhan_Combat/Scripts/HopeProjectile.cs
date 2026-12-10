using UnityEngine;

public class HopeProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float maxRange = 10f;
    public int damage = 50;

    private float travelled;

    void Update()
    {
        float step = Mathf.Min(
            speed * Time.deltaTime,
            maxRange - travelled
        );

        RaycastHit[] hits = Physics.SphereCastAll(
            transform.position,
            0.1f,
            transform.forward,
            step
        );

        WaveEnemy closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            WaveEnemy enemy =
                hit.collider.GetComponentInParent<WaveEnemy>();

            if (enemy != null && hit.distance < closestDistance)
            {
                closestEnemy = enemy;
                closestDistance = hit.distance;
            }
        }

        if (closestEnemy != null)
        {
            closestEnemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        transform.position += transform.forward * step;
        travelled += step;

        if (travelled >= maxRange)
            Destroy(gameObject);
    }
}
