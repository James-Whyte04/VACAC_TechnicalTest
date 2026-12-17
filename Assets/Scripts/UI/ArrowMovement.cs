using UnityEngine;

/* Script for the arrow prefab seen after selecting a conveyor */
public class ArrowMovement : MonoBehaviour
{
    [SerializeField] bool faceCamera = true;
    [SerializeField] float radius = 2.0f;
    [SerializeField] float speed = 1.0f;
    GameObject cameraObject;
    float liveRadius;
    Vector3 centre;
    float theta;

    private void Start()
    {
        centre = transform.position;
        theta = UnityEngine.Random.value * 360.0f;
        cameraObject = GameObject.FindAnyObjectByType<Camera>().gameObject;
        UpdateRadius();
    }

    void Update()
    {
        CalculateTheta();
        if (faceCamera)
        {
            UpdateRadius();
            UpdateRotation();
        }
        UpdatePosition();
    }
    void CalculateTheta()
    {
        theta += speed * Time.deltaTime;
        if (theta >= 360.0f)
            theta -= 360.0f;
    }

    void UpdateRadius()
    {
        Vector3 playerDir = cameraObject.transform.position - transform.position;
        playerDir.Normalize();
        float dot = Vector3.Dot(new Vector3(0, 1, 0), playerDir);
        liveRadius = radius * (1 - Mathf.Abs(dot));
    }

    void UpdatePosition()
    {
        // Calculate the direction of the normal
        Vector3 normal = Vector3.zero;
        if (faceCamera)
            normal = centre - cameraObject.transform.position;
        else
            normal = transform.forward;
        normal.Normalize();

        Vector3 u = Vector3.Cross(transform.right, normal);
        u.Normalize();

        Vector3 v = Vector3.Cross(normal, u);

        Vector3 newPos = centre +
            (liveRadius * Mathf.Cos(theta) * u) +
            (liveRadius * Mathf.Sin(theta) * v);

        transform.position = newPos;
    }

    void UpdateRotation()
    {
        Vector3 normal = transform.position - cameraObject.transform.position;
        Quaternion rotation = Quaternion.LookRotation(normal);
        transform.rotation = rotation;
    }
}
