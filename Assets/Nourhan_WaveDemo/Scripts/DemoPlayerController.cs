using UnityEngine;

public class DemoPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private CharacterController controller;
    private PlayerHealth playerHealth;

    private Vector3 lastDirection = Vector3.forward;
    private Vector3 dashDirection;

    private float dashEndTime;
    private float nextDash;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(x, 0, z).normalized;

        if (movement != Vector3.zero)
            lastDirection = movement;

        if (Input.GetKeyDown(KeyCode.LeftShift)
            && Time.time >= nextDash)
        {
            dashDirection = lastDirection;
            dashEndTime = Time.time + dashDuration;
            nextDash = Time.time + dashCooldown;

            if (playerHealth != null)
                playerHealth.GrantInvincibility(dashDuration);
        }

        if (Time.time < dashEndTime)
        {
            controller.SimpleMove(dashDirection * dashSpeed);
        }
        else
        {
            controller.SimpleMove(movement * moveSpeed);
        }
    }
}
