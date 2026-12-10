using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Connects the wave demo to Mia and the existing final room.
public class CombatRoomIntegration : MonoBehaviour
{
    public MiaController mia;
    public MiaHealth health;
    public Camera roomCamera;
    public Renderer roomFloor;
    public Transform entrance;
    public EnemyPool walkers, lungers;
    public GameObject shadowPrefab, projectilePrefab;
    public int[] walkerCounts = {3, 3, 4};
    public int[] lungerCounts = {0, 2, 6};
    public float spawnWarning = 3f, breakTime = 3f;
    public int wave = 1;
    public bool testingShortcut = false;
    public bool Fighting { get; private set; }
    public Bounds Arena { get; private set; }
    bool started, won, restarting;
    float nextDamage, nextShot;
    Vector3 checkpoint;
    GameObject gate;
    string status = "Enter the red room after solving both puzzles";
    readonly List<GameObject> shadows = new List<GameObject>();
    readonly List<Shot> shots = new List<Shot>();
    readonly List<CombatEnemyMotion> enemies = new List<CombatEnemyMotion>();
    class Shot { public GameObject visual; public Vector3 direction; public float remaining = 10f; }

    void Start()
    {
        Arena = roomFloor.bounds;
        checkpoint = Arena.center + Vector3.up * 1f;
        // A separate gate keeps the original puzzle door and its script intact.
        gate = new GameObject("Combat checkpoint barrier");
        gate.transform.position = entrance.position;
        gate.transform.rotation = entrance.rotation;
        BoxCollider box = gate.AddComponent<BoxCollider>();
        box.size = new Vector3(entrance.lossyScale.x + .3f, entrance.lossyScale.y, 1f);
        gate.SetActive(false);
    }

    bool Inside(Vector3 p, float margin)
    {
        return p.x > Arena.min.x + margin && p.x < Arena.max.x - margin &&
               p.z > Arena.min.z + margin && p.z < Arena.max.z - margin;
    }

    public Vector3 ClampEnemy(Vector3 p)
    {
        p.x = Mathf.Clamp(p.x, Arena.min.x + .8f, Arena.max.x - .8f);
        p.z = Mathf.Clamp(p.z, Arena.min.z + .8f, Arena.max.z - .8f);
        return p;
    }

    void Update()
    {
        if (testingShortcut && !started && Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame)
            Teleport(checkpoint);
        if (!started && Inside(mia.transform.position, 1.5f))
        {
            started = true;
            health.Heal(health.maxHealth);
            gate.SetActive(true);
            StartCoroutine(Waves());
        }
        if (!started || won) return;
        if (health.health <= 0 || !Inside(mia.transform.position, -.5f) || mia.transform.position.y < Arena.center.y - 3f)
        {
            if (!restarting) RestartCombat();
            return;
        }
        if (Fighting && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextShot)
            Shoot();
        UpdateShots();
    }

    IEnumerator Waves()
    {
        while (wave <= walkerCounts.Length)
        {
            status = "Get ready!";
            int total = walkerCounts[wave - 1] + lungerCounts[wave - 1];
            List<Vector3> points = new List<Vector3>();
            for (int i = 0; i < total; i++)
            {
                Vector3 p;
                int tries = 0;
                do {
                    p = new Vector3(Random.Range(Arena.min.x + 1.3f, Arena.max.x - 1.3f), Arena.center.y + 1f,
                                    Random.Range(Arena.min.z + 1.3f, Arena.max.z - 1.3f));
                    tries++;
                } while (tries < 80 && (Vector3.Distance(p, mia.transform.position) < 3f || points.Exists(q => Vector3.Distance(q, p) < 1.6f)));
                points.Add(p);
                if (shadowPrefab != null)
                    shadows.Add(Instantiate(shadowPrefab, new Vector3(p.x, Arena.max.y + .025f, p.z), Quaternion.identity));
            }
            yield return new WaitForSeconds(spawnWarning);
            ClearShadows();
            for (int i = 0; i < total; i++)
            {
                bool lunger = i >= walkerCounts[wave - 1];
                WaveEnemy enemy = (lunger ? lungers : walkers).SpawnEnemy(points[i]);
                foreach (var old in enemy.GetComponentsInChildren<WalkerBehavior>(true)) old.enabled = false;
                foreach (var old in enemy.GetComponentsInChildren<LungerBehavior>(true)) old.enabled = false;
                var motion = enemy.GetComponent<CombatEnemyMotion>();
                if (motion == null) motion = enemy.gameObject.AddComponent<CombatEnemyMotion>();
                motion.Setup(this, lunger);
                enemies.Add(motion);
            }
            Fighting = true;
            status = "Fight! Left click to shoot / Shift + move to dash";
            yield return new WaitUntil(() => walkers.ActiveEnemies() + lungers.ActiveEnemies() == 0);
            Fighting = false;
            ClearShots();
            enemies.Clear();
            status = "Wave cleared!";
            if (wave < walkerCounts.Length) health.Heal(1);
            yield return new WaitForSeconds(breakTime);
            wave++;
        }
        won = true;
        gate.SetActive(false);
        status = "You won!";
    }

    public void DamageMia()
    {
        if (!Fighting || restarting || Time.time < nextDamage || mia.stateName == "MiaDashState") return;
        nextDamage = Time.time + 1f;
        health.TakeDamage(1);
    }

    public Vector3 Separation(CombatEnemyMotion self)
    {
        Vector3 push = Vector3.zero;
        foreach (var other in enemies)
        {
            if (other == null || other == self || !other.gameObject.activeInHierarchy) continue;
            Vector3 delta = self.transform.position - other.transform.position;
            delta.y = 0;
            float distance = delta.magnitude;
            if (distance > .01f && distance < 1.25f) push += delta.normalized * (1.25f - distance);
        }
        return Vector3.ClampMagnitude(push, 1f);
    }

    void Shoot()
    {
        Ray ray = roomCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.up, new Vector3(0, Arena.center.y + 1f, 0));
        if (!plane.Raycast(ray, out float distance)) return;
        Vector3 start = mia.transform.position; start.y = Arena.center.y + 1f;
        Vector3 direction = ray.GetPoint(distance) - start; direction.y = 0;
        if (direction.sqrMagnitude < .001f) return;
        direction.Normalize();
        GameObject visual = Instantiate(projectilePrefab, start + direction * .65f, Quaternion.LookRotation(direction));
        foreach (var old in visual.GetComponentsInChildren<HopeProjectile>(true)) old.enabled = false;
        foreach (var collider in visual.GetComponentsInChildren<Collider>()) collider.enabled = false;
        shots.Add(new Shot {visual = visual, direction = direction});
        nextShot = Time.time + .4f;
    }

    void UpdateShots()
    {
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            Shot s = shots[i];
            if (s.visual == null) { shots.RemoveAt(i); continue; }
            float step = Mathf.Min(12f * Time.deltaTime, s.remaining);
            Vector3 origin = s.visual.transform.position;
            RaycastHit[] hits = Physics.SphereCastAll(origin, .12f, s.direction, step, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            System.Array.Sort(hits, (a,b) => a.distance.CompareTo(b.distance));
            bool stop = false;
            foreach (var hit in hits)
            {
                if (hit.collider.GetComponentInParent<MiaController>() != null) continue;
                var enemy = hit.collider.GetComponentInParent<WaveEnemy>();
                if (enemy != null && enemy.gameObject.activeInHierarchy && enemy.currentHealth > 0)
                {
                    var motion = enemy.GetComponent<CombatEnemyMotion>();
                    if (motion != null) motion.Hit(50); else enemy.TakeDamage(50);
                    stop = true; break;
                }
                if (!hit.collider.isTrigger && enemy == null) { stop = true; break; }
            }
            s.visual.transform.position += s.direction * step;
            s.remaining -= step;
            if (stop || s.remaining <= 0 || !Inside(s.visual.transform.position, 0))
            { Destroy(s.visual); shots.RemoveAt(i); }
        }
    }

    void ClearShots() { foreach (var shot in shots) if (shot.visual != null) Destroy(shot.visual); shots.Clear(); }
    void ClearShadows() { foreach (var shadow in shadows) if (shadow != null) Destroy(shadow); shadows.Clear(); }
    void Teleport(Vector3 p)
    {
        mia.rb.position = p; mia.transform.position = p;
        mia.rb.linearVelocity = Vector3.zero; mia.rb.angularVelocity = Vector3.zero;
        mia.dashTimer = 0; mia.dashCooldownTimer = 0;
        Physics.SyncTransforms();
    }
    void RestartCombat()
    {
        restarting = true; Fighting = false;
        StopAllCoroutines(); ClearShadows(); ClearShots();
        walkers.ResetPool(); lungers.ResetPool(); enemies.Clear();
        Teleport(checkpoint); health.Heal(health.maxHealth); nextDamage = Time.time + 1f;
        // Keep completed waves and puzzles. Retry only the current combat checkpoint.
        wave = Mathf.Min(wave, walkerCounts.Length);
        restarting = false; StartCoroutine(Waves());
    }
    void OnGUI()
    {
        if (!started) return;
        GUI.Box(new Rect(15, 15, 350, 112), "Final combat room");
        GUI.Label(new Rect(25, 40, 320, 22), "Wave " + Mathf.Min(wave, walkerCounts.Length) + " / " + walkerCounts.Length + "   Enemies: " + (walkers.ActiveEnemies() + lungers.ActiveEnemies()));
        GUI.Label(new Rect(25, 62, 320, 22), "Composure: " + health.health + " / " + health.maxHealth);
        for (int i = 0; i < health.maxHealth; i++) { GUI.color = i < health.health ? new Color(1,.25f,.3f) : Color.gray; GUI.Box(new Rect(25 + i*30, 85, 25, 16), ""); }
        GUI.color = Color.white;
        GUI.Label(new Rect(25, 103, 330, 22), status);
        if (won && GUI.Button(new Rect(15, 140, 350, 36), "Play again"))
        {
            string path = gameObject.scene.path;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            if (SceneUtility.GetBuildIndexByScenePath(path) >= 0) SceneManager.LoadScene(path);
            else Debug.LogWarning("Add FullMap_Integrated to the build scene list to enable restart in a standalone build.");
#endif
        }
    }
}
