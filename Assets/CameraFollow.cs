using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float yOffset = 0f;
    public bool onlyMoveUp = true;

    private float highestY;

    void Start()
    {
        highestY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float desiredY = target.position.y + yOffset;
        if (onlyMoveUp)
        {
            if (desiredY > highestY) highestY = desiredY;
            desiredY = highestY;
        }

        transform.position = new Vector3(transform.position.x, desiredY, transform.position.z);
    }
}