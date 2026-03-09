using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    public float[] lanes = { -6f, 2f, 10f };

    public float minSpawnDistance = 60f;
    public float maxSpawnDistance = 120f;

    public float spawnInterval = 3f;

    private Transform player;
    private float lastSpawnZ;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(3f);

        while (true)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        int laneIndex = Random.Range(0, lanes.Length);
        int enemyIndex = Random.Range(0, enemyPrefabs.Length);

        float spawnDistance = Random.Range(minSpawnDistance, maxSpawnDistance);
        float spawnZ = player.position.z + spawnDistance;

        if (spawnZ < lastSpawnZ + 25f)
            spawnZ = lastSpawnZ + 25f;

        lastSpawnZ = spawnZ;

        Vector3 spawnPosition = new Vector3(
            lanes[laneIndex],
            player.position.y,
            spawnZ
        );

        GameObject enemy = Instantiate(
            enemyPrefabs[enemyIndex],
            spawnPosition,
            Quaternion.Euler(0f, 180f, 0f)
        );

        EnemyVehicle ev = enemy.GetComponent<EnemyVehicle>();

        if (ev != null)
            ev.Speed = Random.Range(10f, 18f);
    }
}