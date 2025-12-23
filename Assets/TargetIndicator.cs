using UnityEngine;

public class TargetIndicator : MonoBehaviour
{
    public Transform target;  // the enemy we follow
    public Vector3 offset = new Vector3(0, 2f, 0); // fallback offset

    void Update()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
        else
        {
            gameObject.SetActive(false); // hide when no target
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        // Check if enemy has "TargetPoint"
        Transform markerPoint = target.Find("TargetPoint");
        if (markerPoint != null)
            transform.position = markerPoint.position;
        else
            transform.position = target.position + offset;

        gameObject.SetActive(true);
    }
}
