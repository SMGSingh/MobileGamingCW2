using UnityEngine;

public class SecurityDroneController : Entity
{
    public Vector2 m_targetMoveLocation;

    public float m_damageCooldown = 0.25f;
    float m_originalCooldown = 0.25f;

    public float m_avoidanceLookAhead = 0.5f;

    bool m_isAvoidingObstacle = false;
    Vector2 m_avoidanceDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_originalCooldown = m_damageCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 targetMovementDirection = m_targetMoveLocation - new Vector2(transform.position.x, transform.position.y);

        targetMovementDirection = Vector2.ClampMagnitude(targetMovementDirection, 1);

        if (targetMovementDirection == Vector2.zero)
            return;

        float checkDistance = Mathf.Max(
            m_movementSpeed * Time.deltaTime,
            m_avoidanceLookAhead
        );

        // Check whether if direct route to player is clear
        bool directPathBlocked = IsMovementBlocked(
            targetMovementDirection,
            checkDistance
        );

        // If already avoiding an obstacle, continue around it.
        if (m_isAvoidingObstacle)
        {
            if (!directPathBlocked)
            {
                m_isAvoidingObstacle = false;
            }
            else if (IsMovementBlocked(m_avoidanceDirection, checkDistance))
            {
                // Try going around the opposite side instead.
                Vector2 oppositeDirection = -m_avoidanceDirection;

                if (!IsMovementBlocked(oppositeDirection, checkDistance))
                    m_avoidanceDirection = oppositeDirection;
                else
                    return;
            }
        }

        // If not already avoiding something, check for an obstacle.
        if (!m_isAvoidingObstacle && directPathBlocked)
        {
            Vector2 leftDirection = new Vector2(
                -targetMovementDirection.y,
                targetMovementDirection.x
            );

            Vector2 rightDirection = new Vector2(
                targetMovementDirection.y,
                -targetMovementDirection.x
            );

            bool leftBlocked = IsMovementBlocked(leftDirection, checkDistance);
            bool rightBlocked = IsMovementBlocked(rightDirection, checkDistance);

            if (leftBlocked && rightBlocked)
                return;

            if (!leftBlocked && !rightBlocked)
            {
                // Choose whichever direction takes drone closer to the player.
                Vector2 leftPosition = m_rigidbody.position + leftDirection * checkDistance;
                Vector2 rightPosition = m_rigidbody.position + rightDirection * checkDistance;

                float leftDistance = (m_targetMoveLocation - leftPosition).sqrMagnitude;
                float rightDistance = (m_targetMoveLocation - rightPosition).sqrMagnitude;

                m_avoidanceDirection = leftDistance < rightDistance
                    ? leftDirection
                    : rightDirection;
            }
            else
            {
                m_avoidanceDirection = leftBlocked
                    ? rightDirection
                    : leftDirection;
            }

            m_isAvoidingObstacle = true;
        }

        // Move either towards the player or around the obstacle.
        if (m_isAvoidingObstacle)
            MoveEntity(m_avoidanceDirection);
        else
            MoveEntity(targetMovementDirection);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.rigidbody == null)
            return;

        if (collision.rigidbody.name.Contains("Bullet"))
        {
            ChangeHealth(-collision.rigidbody.GetComponent<BulletController>().m_damage);

            Destroy(collision.rigidbody.gameObject);
        }

        if (collision.rigidbody.name.Contains("Player"))
        {
            m_damageCooldown -= Time.deltaTime;

            if (m_damageCooldown <= 0)
            {
                collision.rigidbody.GetComponent<PlayerController>().ChangeHealth(-m_attackDamage);

                m_damageCooldown = m_originalCooldown;
            }
        }
    }

    public override void OnDeath()
    {
        Destroy(gameObject);

        SecurityDroneManager.instance.m_SecurityDroneList.Remove(this);

        SecurityDroneManager.instance.SpawnNPC();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody == null)
            return;

        if (collision.rigidbody.name.Contains("Player"))
        {
            m_damageCooldown = m_originalCooldown;
        }
    }
}