using UnityEngine;

public class DemoPlayerCombat : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireCooldown = 0.4f;

    private float nextShot;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)
            && Time.time >= nextShot)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (Camera.main == null || projectilePrefab == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(
            Input.mousePosition
        );

        Plane ground = new Plane(
            Vector3.up, transform.position
        );

        if (ground.Raycast(ray, out float distance))
        {
            Vector3 target = ray.GetPoint(distance);
            Vector3 direction = target - transform.position;

            direction.y = 0;

            if (direction.sqrMagnitude < 0.001f)
                return;

            direction.Normalize();

            Vector3 spawnPosition =
                transform.position + direction * 0.7f;

            Instantiate(
                projectilePrefab,
                spawnPosition,
                Quaternion.LookRotation(direction)
            );

            nextShot = Time.time + fireCooldown;
        }
    }
}
