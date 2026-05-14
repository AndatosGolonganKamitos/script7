using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;

    private int currentPoint = 0;

    [Header("Chase")]
    public Transform player;
    public float chaseSpeed = 4f;
    public float detectionRadius = 5f;

    [Range(0, 360)]
    public float fieldOfView = 90f;

    private Vector3 lastPatrolPosition;

    enum EnemyState
    {
        Patrol,
        Chase,
        Return
    }

    private EnemyState currentState;

    void Start()
    {
        currentState = EnemyState.Patrol;
    }

    void Update()
    {
        if (player == null) return;

        bool bisaLihatPlayer = CanSeePlayer();

        // DETEKSI PLAYER
        if (bisaLihatPlayer)
        {
            currentState = EnemyState.Chase;
        }
        else
        {
            if (currentState == EnemyState.Chase)
            {
                currentState = EnemyState.Return;
            }
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Return:
                ReturnToPatrol();
                break;
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[currentPoint];

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            patrolSpeed * Time.deltaTime
        );

        Flip(target.position);

        // kalau sampai point
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;

            if (currentPoint >= patrolPoints.Length)
            {
                currentPoint = 0;
            }
        }

        lastPatrolPosition = target.position;
    }

    void ChasePlayer()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            chaseSpeed * Time.deltaTime
        );

        Flip(player.position);
    }

    void ReturnToPatrol()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            lastPatrolPosition,
            patrolSpeed * Time.deltaTime
        );

        Flip(lastPatrolPosition);

        if (Vector2.Distance(transform.position, lastPatrolPosition) < 0.1f)
        {
            currentState = EnemyState.Patrol;
        }
    }

    bool CanSeePlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > detectionRadius)
            return false;

        Vector2 directionToPlayer =
            (player.position - transform.position).normalized;

        float angle =
            Vector2.Angle(transform.right, directionToPlayer);

        if (angle < fieldOfView / 2f)
        {
            return true;
        }

        return false;
    }

    void Flip(Vector3 target)
    {
        Vector3 scale = transform.localScale;

        if (target.x < transform.position.x)
        {
            scale.x = -Mathf.Abs(scale.x);
        }
        else
        {
            scale.x = Mathf.Abs(scale.x);
        }

        transform.localScale = scale;
    }

    // GIZMOS
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Vector3 leftBoundary = Quaternion.Euler(
            0,
            0,
            fieldOfView / 2
        ) * transform.right;

        Vector3 rightBoundary = Quaternion.Euler(
            0,
            0,
            -fieldOfView / 2
        ) * transform.right;

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            transform.position,
            transform.position + leftBoundary * detectionRadius
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position + rightBoundary * detectionRadius
        );
    }
}