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

    public void Follow(Transform target)
    {
        Debug.Log($"Camera following {target?.root.name}\n{System.Environment.StackTrace}");
        this.target = target;
    }

    // runs after character movement, which is in Update
    void LateUpdate()
    {
        if (target)
        {
            Camera.transform.SetPositionAndRotation(target.position, target.rotation);
        }
        else
        {
            // if there is no target spin at 10 degress per second
            Camera.transform.Rotate(0f, 10f * Time.deltaTime, 0f, Space.World);
        }
    }
}