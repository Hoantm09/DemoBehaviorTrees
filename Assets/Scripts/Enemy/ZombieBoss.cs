using UnityEngine;

public class BossZombie : EnemyBase
{
    public float specialAttackCooldown = 5f;
    private float lastSpecialAttack;

    void Update()
    {
        DoBehavior();
    }

    public override void DoBehavior()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            if (Time.time - lastSpecialAttack >= specialAttackCooldown)
            {
                lastSpecialAttack = Time.time;
                SpecialAttack();
            }
            else
            {
                AttackPlayer(); // attack thường
            }
        }
        else if (distance <= chaseRange * 1.5f)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + dir * (moveSpeed * 1.2f) * Time.deltaTime);
        }
    }

    void SpecialAttack()
    {
        Debug.Log("Boss tung chiêu đặc biệt!");
        player.GetComponent<PlayerController>().TakeDamage(attackDamage * 3);
    }
}
