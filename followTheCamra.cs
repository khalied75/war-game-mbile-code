using UnityEngine;

public class followTheCamra : MonoBehaviour
{
    [SerializeField] private float sensitivity = 200f;

    float xRotation = 0f;
    float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float inputX = 0f;
        float inputY = 0f;

        // ?? Mouse Input
        inputX = Input.GetAxis("Mouse X");
        inputY = Input.GetAxis("Mouse Y");

        // ?? Touch Input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                inputX = touch.deltaPosition.x * 0.1f;
                inputY = touch.deltaPosition.y * 0.1f;
            }
        }

        yRotation += inputX * sensitivity * Time.deltaTime;
        xRotation -= inputY * sensitivity * Time.deltaTime;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}