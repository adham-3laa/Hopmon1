using UnityEngine;

/// <summary>
/// Smooth third-person follow camera with a fixed angled offset.
/// Retro top-angled perspective similar to early PS1/PC platformers.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform Target;

    [Header("Offset — tune for best retro angle")]
    public Vector3 Offset = new Vector3(0f, 9f, -9f);

    [Header("Smoothing")]
    public float FollowSpeed  = 8f;
    public float RotateSpeed  = 5f;

    // Keep a fixed look direction — no camera rotation with player
    private Vector3 _fixedLookDir;

    private void Start()
    {
        if (Target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) Target = player.transform;
        }
        _fixedLookDir = (Vector3.zero - Offset).normalized;
    }

    private void LateUpdate()
    {
        if (Target == null) return;

        Vector3 desiredPos = Target.position + Offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * FollowSpeed);

        // Always look toward player position from above-behind
        Quaternion desiredRot = Quaternion.LookRotation(Target.position - transform.position);
        transform.rotation = Quaternion.Lerp(transform.rotation, desiredRot, Time.deltaTime * RotateSpeed);
    }
}
