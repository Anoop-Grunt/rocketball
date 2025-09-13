using UnityEngine;

public class camfollow : MonoBehaviour
{
    private float yaw;
    private float pitch;
    public float mouseSensitivity = 10f;
    public Transform playerTransform;

    // Start is called before the first frame update
    private void Start()
    {
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        transform.position = playerTransform.position - 3 * (transform.forward);
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.eulerAngles = new Vector3(pitch, yaw, 0);
    }
}