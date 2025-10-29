using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyScript : MonoBehaviour
{
    [SerializeField][Range(0.1f, 10f)] private float attackRadius = 1f;
    [SerializeField] private Transform route;
    [SerializeField] private EnemyAnimations enemyAnimations;
    [SerializeField] private PlayerDetect playerDetect;
    private NavMeshAgent navMeshAgent;

    [Range(1, 60)] public float updatePerSecond = 60;
    [Range(1, 360)] public float rotationSpeed = 240;

    private StateManager stateManager;

    private bool isAttacking = false;

    private PatrolState patrolState;
    private ChaseState chaseState;
    private AttackState attackState;

    public bool IsAttacking { get { return isAttacking; } set { isAttacking = value; } }
    public float AttackRadius { get { return attackRadius; } }

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        stateManager = new StateManager();
        StartCoroutine(UpdateCall());
        playerDetect.AttackRadius = attackRadius;

        patrolState = new PatrolState(this, route);
        chaseState = new ChaseState(this, playerDetect);
        attackState = new AttackState(this, playerDetect);
        stateManager.ChangeState(patrolState);
    }

    private IEnumerator UpdateCall()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f / updatePerSecond);
            UpdateState();
        }
    }

    private void UpdateState()
    {
        if (playerDetect.PlayerDetected)
        {
            if (playerDetect.DistanceToPlayer <= attackRadius)
            {
                stateManager.ChangeState(attackState);
            }
            else
            {
                stateManager.ChangeState(chaseState);
            }
        }
        else
        {
            stateManager.ChangeState(patrolState);
        }

        
        stateManager.Update();
    }

    public void MoveTo(Vector3 point)
    {
        navMeshAgent.SetDestination(point);
    }

    public void RotateTo(Vector3 porint)
    {
        Vector3 direction = porint - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, rotationSpeed * updatePerSecond);
    }

    public void Stop(bool value)
    {
        navMeshAgent.isStopped = value;
    }

    public void PlayAttackAnimation()
    {
        enemyAnimations.Attack();
    }

    public void AttackStart()
    {
        isAttacking = true;
    }

    public void Attack()
    {
        GameObject player = playerDetect.ProximityCheck(attackRadius);

        if (player != null)
        {
            Vector3 dir = player.transform.position - transform.position;

            if (Vector3.Angle(transform.forward, dir) < 10f)
            {
                player.GetComponent<HPScript>().TakeDamage();
            }
        }
    }
    
    public void EndAttack()
    {
        isAttacking = false;
        enemyAnimations.EndAttack();

        Debug.Log("End Attack" + isAttacking);
    }
}
