using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public EnemyPool walkerPool;
    public EnemyPool lungerPool;
    public GameObject shadowPrefab;

    public int[] walkersPerWave = { 3, 3, 4 };
    public int[] lungersPerWave = { 0, 2, 3 };

    public float timeBetweenWaves = 2f;
    public float warningTime = 3f;

    public int currentWave = 1;

    private bool restartRequested;
    private string waveStatus = "Preparing";

    void Start()
    {
        currentWave = 1;
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        while (currentWave <= walkersPerWave.Length)
        {
            restartRequested = false;
            int index = currentWave - 1;

            int walkers = walkersPerWave[index];
            int lungers = lungersPerWave[index];
            int total = walkers + lungers;

            Vector3[] positions = new Vector3[total];
            GameObject[] shadows = new GameObject[total];

            waveStatus = "Get ready!";

            for (int j = 0; j < total; j++)
            {
                positions[j] = new Vector3(
                    Random.Range(-8f, 8f),
                    1f,
                    Random.Range(-8f, 3f)
                );

                Vector3 shadowPosition = positions[j];
                shadowPosition.y = 0.02f;

                shadows[j] = Instantiate(
                    shadowPrefab,
                    shadowPosition,
                    Quaternion.identity
                );
            }

            yield return new WaitForSeconds(warningTime);

            for (int j = 0; j < total; j++)
            {
                Destroy(shadows[j]);

                if (j < walkers)
                    walkerPool.SpawnEnemy(positions[j]);
                else
                    lungerPool.SpawnEnemy(positions[j]);
            }

            waveStatus = "Fighting";
            Debug.Log("Starting wave " + currentWave);

            yield return new WaitUntil(() =>
                restartRequested ||
                (walkerPool.ActiveEnemies() == 0 &&
                 lungerPool.ActiveEnemies() == 0)
            );

            if (restartRequested)
            {
                walkerPool.ResetPool();
                lungerPool.ResetPool();

                Debug.Log("Restarting wave " + currentWave);
                continue;
            }

            waveStatus = "Wave cleared!";

            PlayerHealth player =
                FindFirstObjectByType<PlayerHealth>();

            if (player != null &&
                currentWave < walkersPerWave.Length)
            {
                player.RestoreComposure();
            }

            Debug.Log("Wave " + currentWave + " cleared!");

            yield return new WaitForSeconds(timeBetweenWaves);

            currentWave++;
        }

        waveStatus = "All waves completed!";
        Debug.Log(waveStatus);
    }

    public void RestartWave()
    {
        if (waveStatus == "Fighting")
        {
            restartRequested = true;
        }
    }

    void OnGUI()
    {
        int displayedWave = Mathf.Min(
            currentWave, walkersPerWave.Length
        );

        GUI.Box(new Rect(15, 15, 220, 115), "Inner Fight");

        GUI.Label(new Rect(25, 40, 200, 20),
            "Wave: " + displayedWave);

        GUI.Label(new Rect(25, 65, 200, 20),
            waveStatus);

        GUI.Label(new Rect(25, 90, 200, 20),
            "Enemies left: " +
            (walkerPool.ActiveEnemies() +
             lungerPool.ActiveEnemies()));

        GUI.enabled = waveStatus == "Fighting";

        if (GUI.Button(new Rect(15, 140, 220, 35),
            "Restart Wave"))
        {
            RestartWave();
        }

        GUI.enabled = true;
    }
}
