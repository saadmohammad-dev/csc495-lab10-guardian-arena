using UnityEngine;
 
public class SimpleFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 9f, -10f);
    public float smoothSpeed = 5f;
 
    private void LateUpdate()
    {
        if (target == null) return;
 
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position, desired, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up);
    }
}
