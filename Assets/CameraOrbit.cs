using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;
    public float distance=2f;
    public float sensitivity=5f;

    private float currentX = 0;
    private float currentY = 0;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        currentX = angles.y;
        currentY = angles.x;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        if (Input.GetMouseButton(1))
        {
            currentX += Input.GetAxis("Mouse X") * sensitivity;
            currentY -= Input.GetAxis("Mouse Y") * sensitivity ;
            currentY = Mathf.Clamp(currentY, -20, 80);
        }

        distance -= Input.mouseScrollDelta.y * 0.5f;
        distance = Mathf.Clamp(distance, 1f, 10f);
        distance = Mathf.Clamp(distance, 1f, 7f);

        if (target != null)
        {
            Vector3 dir = new Vector3(0,0,-distance) ;
            Quaternion rotation = Quaternion.Euler(currentY, currentX,0);
            transform.position = target.position + rotation * dir ;
            transform.LookAt(target.position);
        }
    }
}
