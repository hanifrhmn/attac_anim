using UnityEngine;

public class PlayerTargeting : MonoBehaviour
{
    public EnemyHealth currentTarget;
    public GameObject markerPrefab;          // Drag marker prefab (marker.png) here
    private GameObject activeMarker;         // The current visible marker
    public bool faceCamera = true;           // If true → marker faces camera
    public Vector3 offset = new Vector3(0, 2f, 0); // Default offset if no TargetPoint

    void Update()
    {
        // Auto-switch if current target died
        if (currentTarget != null && currentTarget.isDead)
        {
            AutoSwitchTarget();
        }

        // Manual switch with TAB
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SelectNextEnemy();
        }

        // Keep marker following target
        if (activeMarker != null && currentTarget != null)
        {
            Transform targetPoint = GetTargetPoint(currentTarget.transform);
            activeMarker.transform.position = targetPoint.position;

            // 🧭 Prevent unwanted rotation
            if (faceCamera && Camera.main != null)
            {
                // Billboard — always face camera
                activeMarker.transform.LookAt(Camera.main.transform);
                activeMarker.transform.Rotate(0, 180f, 0); // optional flip if needed
            }
            else
            {
                // Keep upright (no rotation inheritance)
                activeMarker.transform.rotation = Quaternion.identity;
            }
        }
    }

    void SelectNextEnemy()
    {
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();

        if (enemies.Length == 0)
        {
            currentTarget = null;
            UpdateMarker();
            return;
        }

        if (currentTarget == null || currentTarget.isDead)
        {
            currentTarget = GetNextAliveEnemy(enemies, 0);
            UpdateMarker();
            return;
        }

        int currentIndex = System.Array.IndexOf(enemies, currentTarget);
        int nextIndex = (currentIndex + 1) % enemies.Length;

        currentTarget = GetNextAliveEnemy(enemies, nextIndex);
        UpdateMarker();
    }

    void AutoSwitchTarget()
    {
        EnemyHealth[] enemies = FindObjectsOfType<EnemyHealth>();
        currentTarget = GetNextAliveEnemy(enemies, 0);
        UpdateMarker();
    }

    EnemyHealth GetNextAliveEnemy(EnemyHealth[] enemies, int startIndex)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            int index = (startIndex + i) % enemies.Length;
            if (!enemies[index].isDead)
                return enemies[index];
        }
        return null;
    }

    void UpdateMarker()
    {
        // Remove marker if no target
        if (currentTarget == null)
        {
            if (activeMarker != null)
                Destroy(activeMarker);
            return;
        }

        // Create marker if none exists
        if (activeMarker == null)
            activeMarker = Instantiate(markerPrefab, null); // no parent → won’t rotate with enemy

        Transform targetPoint = GetTargetPoint(currentTarget.transform);
        activeMarker.transform.position = targetPoint.position;

        // Ensure no rotation is inherited
        activeMarker.transform.rotation = Quaternion.identity;
    }

    Transform GetTargetPoint(Transform enemyTransform)
    {
        Transform targetPoint = enemyTransform.Find("TargetPoint");
        if (targetPoint != null)
            return targetPoint;

        // fallback — position slightly above enemy
        GameObject temp = new GameObject("TempPoint");
        temp.transform.position = enemyTransform.position + offset;
        Destroy(temp, 0.1f);
        return temp.transform;
    }
}
