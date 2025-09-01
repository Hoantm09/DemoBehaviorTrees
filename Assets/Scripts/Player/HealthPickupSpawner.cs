using UnityEngine;
using System.Collections;

public class HealthPickupSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject healthPickupPrefab;
    public float respawnTime = 10f;
    public float spawnRadius = 5f;
    public LayerMask groundMask;

    [Header("Heal Amount Random")]
    public int minHeal = 50;
    public int maxHeal = 200;

    private GameObject currentPickup;

    void Start()
    {
        SpawnPickup();
    }

    private void SpawnPickup()
    {
        if (healthPickupPrefab == null) return;

        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, 20f, randomCircle.y);

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 50f, groundMask))
        {
            spawnPos = hit.point;
            currentPickup = Instantiate(healthPickupPrefab, spawnPos, Quaternion.identity);

            // Random heal amount cho item này
            int healAmount = Random.Range(minHeal, maxHeal + 1);

            HealthPickup pickup = currentPickup.GetComponent<HealthPickup>();
            if (pickup != null)
            {
                pickup.healAmount = healAmount; // gán số máu random
                pickup.onPickedUp = () =>
                {
                    StartCoroutine(RespawnAfterDelay());
                };
            }

            Debug.Log("Spawn HealthPickup hồi " + healAmount + " máu tại " + spawnPos);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy ground để spawn HealthPickup!");
        }
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnTime);
        SpawnPickup();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
