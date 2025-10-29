using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.AI;

public class EnemyAnimations : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent navMeshAgent;

    private void Start()
    {
        animator = GetComponent<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        animator.SetFloat("speed", navMeshAgent.velocity.magnitude);
    }

    public void Attack()
    {
        animator.SetTrigger("attack");
    }

    public void EndAttack()
    {
        animator.ResetTrigger("attack");
    }
}
