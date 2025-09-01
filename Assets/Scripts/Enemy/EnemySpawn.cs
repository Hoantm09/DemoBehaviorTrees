using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform player;
    public GameObject weakEnemyPrefab;
    public GameObject strongEnemyPrefab;
    public float spawnRadius = 15f;
    public float spawnInterval = 3f;
    public int maxEnemies = 10;

    [Header("Progression Settings")]
    public float difficultyIncreaseInterval = 30f; // sau 30s tăng độ khó
    private float lastDifficultyIncrease;
    private int difficultyLevel = 1;

    private float lastSpawnTime;
    private List<GameObject> aliveEnemies = new List<GameObject>();

    void Start()
    {
        lastDifficultyIncrease = Time.time;
    }

    void Update()
    {
        // Xóa enemy đã chết khỏi list
        aliveEnemies.RemoveAll(e => e == null);

        // Spawn enemy
        if (Time.time - lastSpawnTime >= spawnInterval && aliveEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
            lastSpawnTime = Time.time;
        }

        // Tăng độ khó mỗi 30 giây
        if (Time.time - lastDifficultyIncrease >= difficultyIncreaseInterval)
        {
            IncreaseDifficulty();
            lastDifficultyIncrease = Time.time;
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        // Tìm vị trí spawn ngẫu nhiên quanh player
        Vector3 spawnPos = player.position + Random.insideUnitSphere * spawnRadius;
        spawnPos.y = 50f; // raycast từ trên cao xuống

        // Raycast xuống để tìm ground
        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 100f))
        {
            spawnPos = hit.point; // đặt enemy đúng trên mặt đất
        }
        else
        {
            spawnPos.y = 0f; // fallback nếu không tìm thấy ground
        }

        // Chọn loại enemy theo độ khó
        GameObject prefabToSpawn;
        float chanceStrong = Mathf.Clamp01(0.1f * difficultyLevel);
        if (Random.value < chanceStrong && strongEnemyPrefab != null)
            prefabToSpawn = strongEnemyPrefab;
        else
            prefabToSpawn = weakEnemyPrefab;

        GameObject enemy = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        aliveEnemies.Add(enemy);
        if (enemy.GetComponent<EnemyBase>() == null)
        {
            Debug.LogError($"⚠ Enemy {enemy.name} không có script EnemyBase/EnemyBT!");
        }
        Debug.Log($"Spawned: {enemy.name} | Tổng quái: {aliveEnemies.Count} | Level: {difficultyLevel}");
    }

    void IncreaseDifficulty()
    {
        difficultyLevel++;
        //maxEnemies += 2;
        spawnInterval = Mathf.Max(1f, spawnInterval - 0.2f);
        Debug.Log("Độ khó tăng! Level: " + difficultyLevel);
    }
}
