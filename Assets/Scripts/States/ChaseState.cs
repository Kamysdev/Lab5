using UnityEngine;

public class ChaseState : IState
{
    private EnemyScript enemy;
    private PlayerDetect playerDetect;

    public ChaseState(EnemyScript enemy, PlayerDetect playerDetect)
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
        Vector3 dir = playerDetect.LastPlayerPosition - enemy.transform.position;

        if (Vector3.Angle(enemy.transform.forward, dir) > 10)
        {
            enemy.Stop(true);
            enemy.RotateTo(playerDetect.LastPlayerPosition);
        }
        else
        {
            enemy.Stop(false);
            enemy.MoveTo(playerDetect.LastPlayerPosition);
        }
    }
}
