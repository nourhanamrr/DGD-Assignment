using UnityEngine;

// FullMap contains fixed camera zones but no active CameraManager in the supplied scene.
// Reuse the original camera transforms exactly, only in the integrated copy.
[DefaultExecutionOrder(-100)]
public class IntegratedCameraZones : MonoBehaviour
{
    public MiaController mia;
    public Camera combatCamera;
    public CameraZone combatZone;
    Camera active;
    CameraZone[] zones;
    void Start()
    {
        active = mia.cameraTransform.GetComponent<Camera>();
        zones = FindObjectsByType<CameraZone>(FindObjectsSortMode.None);
    }
    void Update()
    {
        Camera wanted = null;
        if (combatZone.Contains(mia.transform.position)) wanted = combatCamera;
        else foreach (var zone in zones)
        {
            if (zone != combatZone && zone.zoneCamera != null && zone.Contains(mia.transform.position)) { wanted = zone.zoneCamera; break; }
        }
        if (wanted != null && wanted != active)
        {
            if (active != null) active.gameObject.SetActive(false);
            wanted.gameObject.SetActive(true); active = wanted;
        }
        if (active != null && (mia.move == Vector2.zero || mia.cameraTransform == null)) mia.cameraTransform = active.transform;
    }
}
