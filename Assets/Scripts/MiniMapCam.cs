using UnityEngine;

public class MiniMapCam : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float zOffset = -10f;

    private void LateUpdate()
    {
        transform.position = new Vector3(target.position.x, target.position.y, zOffset);
    }
}
