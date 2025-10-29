using System.Linq;
using UnityEngine;

public class PatrolState : IState
{
    private EnemyScript enemy;
    private Transform[] patrolPoints;
    private int currentPointIndex = 0;

    public PatrolState(EnemyScript enemy, Transform route)
    {
        this.enemy = enemy;
        patrolPoints = route.GetComponentsInChildren<Transform>().Where(t => t != route).ToArray();
    }

    public void Enter()
    {
        enemy.Stop(false);
    }

    public void Update()
    {
        if (Vector3.Distance(enemy.transform.position, patrolPoints[currentPointIndex].position) < 1.0f)
        {
            currentPointIndex++;
            if (currentPointIndex >= patrolPoints.Length)
            {
                currentPointIndex = 0;
            }
        }

        Vector3 dir = patrolPoints[currentPointIndex].position - enemy.transform.position;

        if (Vector3.Angle(enemy.transform.forward, dir) > 10f)
        {
            enemy.RotateTo(patrolPoints[currentPointIndex].position);
        }
        else
        {
            enemy.MoveTo(patrolPoints[currentPointIndex].position);
        }
    }

    public void Exit()
    {
        enemy.Stop(true);
    }

}
