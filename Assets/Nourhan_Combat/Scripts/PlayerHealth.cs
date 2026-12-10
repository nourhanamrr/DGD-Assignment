using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxComposure = 3;
    public int currentComposure;
    public float invincibilityTime = 1f;
    public WaveManager waveManager;

    private float nextDamageTime;
    private Vector3 startingPosition;

    void Start()
    {
        currentComposure = maxComposure;
        startingPosition = transform.position;
    }

    public void TakeDamage(int damage)
    {
        if (Time.time < nextDamageTime)
            return;

        currentComposure -= damage;
        nextDamageTime = Time.time + invincibilityTime;

        Debug.Log("Composure: " + currentComposure);

        if (currentComposure <= 0)
            Respawn();
    }

    public void GrantInvincibility(float duration)
    {
        nextDamageTime = Mathf.Max(
            nextDamageTime, Time.time + duration
        );
    }

    void Respawn()
    {
        if (waveManager != null)
            waveManager.RestartWave();

        CharacterController controller =
            GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        transform.position = startingPosition;

        if (controller != null)
            controller.enabled = true;

        currentComposure = maxComposure;
    }

    public void RestoreComposure()
    {
        currentComposure = Mathf.Min(
            currentComposure + 1, maxComposure
        );
    }

    void OnGUI()
    {
        GUI.Box(new Rect(15, 185, 220, 45),
            "Composure: " + currentComposure +
            " / " + maxComposure);
    }
}
