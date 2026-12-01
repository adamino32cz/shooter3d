using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 11f, -13f);
    public Vector3 lookOffset = new Vector3(0f, 0.4f, 7f);
    public float follow = 6f;

    void LateUpdate()
    {
        if (!target) return;
        var want = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, want, 1f - Mathf.Exp(-follow * Time.deltaTime));
        var look = target.position + lookOffset;
        var rot = Quaternion.LookRotation((look - transform.position).normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, 1f - Mathf.Exp(-follow * Time.deltaTime));
    }
}
