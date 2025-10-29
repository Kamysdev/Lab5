using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Vector3 = UnityEngine.Vector3;

public class PlayerDetect : MonoBehaviour
{
    [SerializeField][Range(1f, 100f)] private float detectionDistance = 5f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;

    private Vector3 lastPlayerPosition;
    private bool isChasing = false;
    private bool detected = false;
    private float distanceToPlayer;
    private float attackRadius = 0;

    public Vector3 LastPlayerPosition { get { return lastPlayerPosition; } }

    public bool IsChasing { get { return isChasing; } }

    public bool PlayerDetected { get { return detected; } }

    public float DistanceToPlayer { get { return distanceToPlayer; } }

    public float AttackRadius { get { return attackRadius; } set { attackRadius = value; } }


    private void Update()
    {
        StartCoroutine(ChasePlayer());
    }

    public GameObject ProximityCheck(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, playerLayer);

        if (colliders.Length > 0)
        {
            return colliders[0].gameObject;
        }
        return null;
    }

    IEnumerator ChasePlayer()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);

            Collider[] colliders = Physics.OverlapSphere(transform.position, detectionDistance, playerLayer);


            if (detected == true)
            {
                if (Vector3.Distance(transform.position, lastPlayerPosition) <= attackRadius)
                {
                    detected = false;
                }
            }

            if (colliders.Length > 0)
            {
                distanceToPlayer = Vector3.Distance(transform.position, colliders[0].transform.position);
                Vector3 direction = colliders[0].transform.position - transform.position;

                if (Physics.Raycast(transform.position, direction, DistanceToPlayer, obstacleLayer) == false)
                {
                    detected = true;
                    lastPlayerPosition = colliders[0].transform.position;
                }
            }
        }
    }
}
