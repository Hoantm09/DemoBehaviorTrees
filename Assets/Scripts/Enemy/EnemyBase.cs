using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 50;
    protected int currentHealth;

    public float moveSpeed = 3f;
    public float chaseRange = 10f;
    public float attackRange = 2f;

    [Header("Combat")]
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;
    private float lastAttackTime;

    [Header("UI")]
    public GameObject healthBarWorldPrefab;
    protected HealthBar healthBar;
    public Vector3 healthBarOffset = new Vector3(0, 0.002f, 0); // vị trí cố định trên đầu

    protected Transform player;
    protected Rigidbody rb;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Tạo thanh máu trên đầu
        if (healthBarWorldPrefab != null)
        {
            GameObject hb = Instantiate(healthBarWorldPrefab, Vector3.zero, Quaternion.identity);
            healthBar = hb.GetComponent<HealthBar>();

            // Gán target + offset
            healthBar.SetTarget(transform);
            healthBar.offset = healthBarOffset;

            // Khởi tạo HP
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " bị đánh! Máu còn: " + currentHealth);

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void AttackPlayer()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            if (player != null)
            {
                PlayerController pc = player.GetComponent<PlayerController>();
                if (pc != null)
                {
                    pc.TakeDamage(attackDamage);
                    Debug.Log(name + " tấn công Player gây " + attackDamage + " damage!");
                }
            }
        }
    }

    protected virtual void Die()
    {
        Debug.Log(name + " đã chết!");

        if (healthBar != null)
            Destroy(healthBar.gameObject);

        Destroy(gameObject);
    }

    public abstract void DoBehavior(); // FSM/BT implement riêng
}
