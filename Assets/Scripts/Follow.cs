using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 desirablePosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desirablePosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
