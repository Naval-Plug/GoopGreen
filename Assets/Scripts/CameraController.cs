using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float mouseSens = 100f;
    private float xRot, yRot;
    private float currX, currY;
    private float xRotVelocity;
    private float yRotVelocity;
    public GameObject lookAt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        xRot += -Input.GetAxis("Mouse Y") * mouseSens;
        yRot += Input.GetAxis("Mouse X") * mouseSens;
        xRot = Mathf.Clamp(xRot, -88, 55); //Locks up and down rotation

        currX = Mathf.SmoothDamp(currX, xRot, ref xRotVelocity, 0.1f);
        currY = Mathf.SmoothDamp(currY, yRot, ref yRotVelocity, 0.1f);

        lookAt.transform.rotation = Quaternion.Euler(currX, currY, 0f);
        
    }
}
