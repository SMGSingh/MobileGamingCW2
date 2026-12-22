using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerController))]
public class PlayerAttackController : MonoBehaviour
{
    PlayerController m_playerController;

    public GameObject m_bulletPrefab;

    public float m_attackSpeed;

    public enum m_FireMode
    {
        SemiAuto,
        FullAuto
    }

    public m_FireMode m_fireMode;

    public int m_maxBullets = 30;
    public float m_reloadTime = 10f;

    int m_currentBullets;
    bool m_isReloading = false;

    void Start()
    {
        m_playerController = GetComponent<PlayerController>();
        m_currentBullets = m_maxBullets;
    }

    void Update()
    {
        PlayerInput();
    }

    void PlayerInput()
    {
        Vector3 aimPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        aimPosition.z = 0;

        Vector3 aimDirection = aimPosition - transform.position;

        aimDirection = aimDirection.normalized;

        if (Input.GetKeyDown(KeyCode.Mouse0) && !m_isReloading)
        {
            SpawnBullet(aimDirection);
        }
    }

    void SpawnBullet(Vector3 aimDirection)
    {
        GameObject bullet = Instantiate(m_bulletPrefab, transform.position, Quaternion.identity);

        var bC = bullet.GetComponent<BulletController>();
        bC.m_direction = aimDirection;
        bC.m_damage = m_playerController.m_attackDamage;

        m_currentBullets--;

        if (m_currentBullets <= 0)
        {
            StartCoroutine(Reload());
        }
    }

    IEnumerator Reload()
    {
        m_isReloading = true;

        yield return new WaitForSeconds(m_reloadTime);

        m_currentBullets = m_maxBullets;
        m_isReloading = false;
    }
}