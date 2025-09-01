using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 20;
    public System.Action onPickedUp; // callback báo cho spawner

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController playerHealth = other.GetComponent<PlayerController>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
                Debug.Log("Player nhặt item hồi máu +" + healAmount);

                onPickedUp?.Invoke(); // báo cho spawner
                Destroy(gameObject);
            }
        }
    }
}
