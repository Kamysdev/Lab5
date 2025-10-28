using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    private Animator animator;
    private UnityEngine.AI.NavMeshAgent navMeshAgent;

    private void Start()
    {
        animator = GetComponent<Animator>();
        navMeshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    private void Update()
    {
        navMeshAgent.SetFloat("speed", navMeshAgent.velocity.magnitude);
    }

    public void Death()
    {
        animator.SetBool("dead", true);
    }
}
