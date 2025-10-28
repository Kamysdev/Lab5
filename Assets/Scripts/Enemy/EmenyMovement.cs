using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.AI;
using System.Linq;
using System.Collections;
using System.Numerics;
using Vector3 = UnityEngine.Vector3;

public class EmenyLogic : MonoBehaviour
{
    [SerializeField][Range(1f, 10f)] private float attackRadius = 1.5f;
    [SerializeField] private PlayerDetect playerDetector;
    [SerializeField] private EnemyAnimations enemyAnimations;
    [SerializeField] private Transform route;
    private Transform[] waypoints;
    private int currentIndex = 0;
    private NavMeshAgent agent;
    
    private bool attacking = false;

    private void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        waypoints = route.GetComponentsInChildren<Transform>().Where(t => t != route).ToArray();
        agent.SetDestination(waypoints[currentIndex].position);
    }

    private void Update()
    {
        if (playerDetector.PlayerDetected == false)
        {
            if (Vector3.Distance(transform.position, waypoints[currentIndex].position) < 1.0f)
            {
                currentIndex++;
                if (currentIndex >= waypoints.Length)
                {
                    currentIndex = 0;
                }
            }
            agent.SetDestination(waypoints[currentIndex].position);
        }
        else
        {
            if (playerDetector.DistanceToPlayer > attackRadius)
            {
                agent.SetDestination(playerDetector.LastPlayerPosition);
            }
            else
            {
                if (attacking == false)
                {
                    attacking = true;
                    enemyAnimations.Attack();
                }
            }
        }
    }

    public void Attack()
    {
        GameObject player = playerDetector.ProximityCheck(attackRadius);

        if (player != null)
        {
            player.GetComponent<HPScript>().TakeDamage();
        }
    }
    
    public void EndAttack()
    {
        attacking = false;
    }
}
