using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask ground;
    private bool isDead = false;
    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void OnDeath()
    {
        isDead = true;
        GetComponent<Collider>().enabled = false;
        agent.enabled = false;
    }

    private void OnAttack()
    {
        RaycastHit hit; 
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out hit, 500f, ground)) 
            agent.SetDestination(hit.point);
    }
}
