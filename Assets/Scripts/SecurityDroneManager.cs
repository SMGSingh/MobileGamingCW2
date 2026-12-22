using UnityEngine;
using System.Collections.Generic;

public class SecurityDroneManager : MonoBehaviour
{
    public static SecurityDroneManager instance;

    public GameObject m_SecurityDronePrefab;
    public int m_maxSecurityDroneAmount;
    public List<SecurityDroneController> m_SecurityDroneList = new List<SecurityDroneController>();

    public float m_SecurityDroneSpeed = 5f;
    public Vector2 m_playerLocation;

    public Vector2 m_verticalBounds;
    public Vector2 m_horizontalBounds;
    public float m_spawnPadding = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);

        SpawnNPC();
    }

    // Update is called once per frame
    void Update()
    {
        ManageNPC();
    }

    public void SpawnNPC()
    {
        GetScreenBounds(); 

        for (int i = m_SecurityDroneList.Count; i <  m_maxSecurityDroneAmount; i++)
        {
            

            int spawnSide = Random.Range(0, 4);
            Vector2 spawnPosition = Vector2.zero; 

            switch (spawnSide)
            {
                case 0:
                    spawnPosition = new Vector2(m_horizontalBounds.y, Random.Range(m_verticalBounds.x, m_verticalBounds.y));
                    break;
                case 1:
                    spawnPosition = new Vector2(m_horizontalBounds.x, Random.Range(m_verticalBounds.x, m_verticalBounds.y));
                    break;
                case 2:
                    spawnPosition = new Vector2(Random.Range(m_horizontalBounds.x, m_horizontalBounds.y), m_verticalBounds.y);
                    break;
                case 3:
                    spawnPosition = new Vector2(Random.Range(m_horizontalBounds.x, m_horizontalBounds.y), m_verticalBounds.x);
                    break;

            }

            GameObject temp = Instantiate(m_SecurityDronePrefab);
            temp.transform.position = spawnPosition;
            m_SecurityDroneList.Add(temp.GetComponent<SecurityDroneController>());
        }
    }

    public void UpdateList(SecurityDroneController controller)
    {

    }

    public void ManageNPC()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        m_playerLocation = player.transform.position;

        foreach (SecurityDroneController nC in m_SecurityDroneList)
        {
            nC.m_movementSpeed = m_SecurityDroneSpeed;
            nC.m_targetMoveLocation = m_playerLocation;
        }
    }

    void GetScreenBounds()
    {
        float verticalBounds = Camera.main.orthographicSize;
        float horizontalBounds = verticalBounds * Screen.width / Screen.height;

        float tempVertical = verticalBounds + m_spawnPadding;
        float tempHorizontal = horizontalBounds + m_spawnPadding;

        Vector2 currentCameraPosition = Camera.main.transform.position;

        m_verticalBounds = new Vector2(currentCameraPosition.y - tempVertical, currentCameraPosition.y + tempVertical);
        m_horizontalBounds = new Vector2(currentCameraPosition.x - tempHorizontal, currentCameraPosition.x + tempHorizontal);
    }
}
