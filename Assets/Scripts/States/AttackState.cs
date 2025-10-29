using UnityEngine;

public class AttackState : IState
{
    private EnemyScript enemy;
    private PlayerDetect playerDetect;

    public AttackState(EnemyScript enemy, PlayerDetect playerDetect)
    {
        this.enemy = enemy;
        this.playerDetect = playerDetect;
    }

    public void Enter()
    {
        enemy.Stop(false);
    }

    public void Exit()
    {
        enemy.Stop(true);
    }

    public void Update()
    {
        if (enemy.IsAttacking == false)
        {
            if (playerDetect.DistanceToPlayer <= enemy.AttackRadius)
            {
                Vector3 dir = playerDetect.LastPlayerPosition - enemy.transform.position;

                if (Vector3.Angle(enemy.transform.forward, dir) > 10)
                    enemy.RotateTo(playerDetect.LastPlayerPosition);
                else
                        enemy.PlayAttackAnimation();
            }
        }
    }
}
