using UnityEngine;

public class WeakZombie : EnemyBase
{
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
            AttackPlayer(); // có cooldown
        }
        else if (distance <= chaseRange)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + dir * moveSpeed * Time.deltaTime);
        }
    }
}
