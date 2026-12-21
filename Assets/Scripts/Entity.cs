using UnityEngine;

public class Entity : MonoBehaviour
{
    public Transform m_transform;
    public Rigidbody2D m_rigidbody;
    public float m_health = 100f;
    public float m_movementSpeed = 1f;
    public float m_attackDamage = 5f;

    private ContactFilter2D m_contactFilter;

    public LayerMask m_obstacleLayer;

    private RaycastHit2D[] m_hits = new RaycastHit2D[10];
    
    private void OnEnable()
    {
        m_transform = transform;
        m_rigidbody = GetComponent<Rigidbody2D>();

        m_contactFilter = new ContactFilter2D();
        m_contactFilter.SetLayerMask(m_obstacleLayer);
        m_contactFilter.useTriggers = false;
    }
    public void MoveEntity(Vector2 movementValue)
    {
        if (m_rigidbody == null)
            return;

        Vector2 movement = movementValue * m_movementSpeed * Time.deltaTime;

        if (movement == Vector2.zero)
            return;

        if (IsMovementBlocked(movement.normalized, movement.magnitude))
            return;

        m_rigidbody.MovePosition(m_rigidbody.position + movement);
    }

    public void ChangeHealth(float changeAmount)
    {
        m_health += changeAmount;

        if (m_health <= 0)
            OnDeath();
    }

    public virtual void OnDeath()
    {
        
    }

    public bool IsMovementBlocked(Vector2 direction, float distance)
    {
        if (m_rigidbody == null || distance <= 0)
            return false;

        int hitCount = m_rigidbody.Cast(
            direction.normalized,
            m_contactFilter,
            m_hits,
            distance
        );

        return hitCount > 0;
    }
}
