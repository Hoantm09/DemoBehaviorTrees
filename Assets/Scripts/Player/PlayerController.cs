using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody rb;
    private Vector3 moveInput;

    [Header("Combat")]
    public int maxHealth = 100;
    private int currentHealth;
    public int attackDamage = 20;
    public float attackRange = 2f;
    public float attackCooldown = 0.8f;
    private float lastAttackTime;

    [Header("UI")]
    public GameObject healthBarPrefab; // Prefab thanh máu
    private HealthBar healthBar;       // Script HealthBar
    public Vector3 healthBarOffset = new Vector3(0, 0.002f, 0); // vị trí cố định trên đầu

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        currentHealth = maxHealth;

        // Spawn HealthBar từ prefab, không cần kéo thủ công
        if (healthBarPrefab != null)
        {
            GameObject hbObj = Instantiate(healthBarPrefab, Vector3.zero, Quaternion.identity);
            healthBar = hbObj.GetComponent<HealthBar>();

            // Gán target và offset để HealthBar tự theo Player
            healthBar.SetTarget(transform);
            healthBar.offset = healthBarOffset;

            // Khởi tạo giá trị HP
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    void Update()
    {
        HandleMovement();
        HandleAttack();
        
    }

    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(h, 0, v).normalized;

        if (moveInput.magnitude > 0.1f)
        {
            // Quay mặt theo hướng di chuyển
            transform.forward = moveInput;
        }
    }
    
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void HandleAttack()
    {
        if (Input.GetMouseButtonDown(0) && Time.time - lastAttackTime > attackCooldown)
        {
            lastAttackTime = Time.time;

            // Quét enemy trong vùng tấn công
            Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward, attackRange);

            int hitCount = 0;
            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    EnemyBase enemy = hit.GetComponent<EnemyBase>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(attackDamage);
                        hitCount++;
                    }
                }
            }

            if (hitCount > 0)
                Debug.Log("Player đánh trúng " + hitCount + " enemy!");
            else
                Debug.Log("Player đánh hụt!");
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        Debug.Log("Player nhận damage: " + amount + " | HP còn lại: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        int oldHealth = currentHealth;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
            healthBar.SetHealth(currentHealth);

        Debug.Log("Player hồi máu: " + (currentHealth - oldHealth) + " | Máu hiện tại: " + currentHealth);
    }

    private void Die()
    {
        Debug.Log("Player đã chết!");
        // TODO: Thêm GameOver UI hoặc Respawn
        Destroy(gameObject);

        // Xoá thanh máu khi player chết
        if (healthBar != null)
            Destroy(healthBar.gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward, attackRange);
    }
}
