using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera Camera;
    public static CameraController Main { get; private set; }

    void Awake()
    {
        Main = this;
    }

    private Transform target;
    private Vector3 lastTargetPos;

    public enum Mode { FirstPerson, Track }

    private Mode mode = Mode.FirstPerson;
    public void Follow(Transform target, Mode mode = Mode.FirstPerson)
    {
        this.target = target;
        this.mode = mode;
    }

    // runs after character movement, which is in Update
    void LateUpdate()
    {
        if (target)
        {
            lastTargetPos = target.position;
            if (mode == Mode.FirstPerson)
            {
                Camera.transform.SetPositionAndRotation(target.position, target.rotation);
            } else if (mode == Mode.Track)
            {
                Vector3 toTarget = lastTargetPos - transform.position;
                var want = Quaternion.LookRotation(toTarget);
                float t = Mathf.Exp(-8f * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, want, t);
            }
        }
        else
        {
            // if there is no target spin at 10 degress per second
            Camera.transform.Rotate(0f, 10f * Time.deltaTime, 0f, Space.World);
        }
    }
}