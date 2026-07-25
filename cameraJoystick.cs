using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Min & Max Camera View")]
    private const float YMin = -50f;
    private const float YMax = 50f;

    [Header("Camera Target")]
    public Transform lookAt;

    [Header("Camera Settings")]
    public float cameraDistance = 10f;
    public float cameraSensitivity = 100f;

    [Header("Camera Joystick")]
    public FloatingJoystick floatingJoystick;

    private float currentX = 0f;
    private float currentY = 0f;

    private void Start()
    {
        if (lookAt != null)
        {
            currentX = lookAt.eulerAngles.y;
        }
    }

    private void LateUpdate()
    {
        if (lookAt == null || floatingJoystick == null)
        {
            return;
        }

        //  Õ—Ìﬂ «·ﬂ«„Ì—« Ì„Ì‰ ÊÌ”«—.
        currentX += floatingJoystick.Horizontal
                    * cameraSensitivity
                    * Time.deltaTime;

        //  Õ—Ìﬂ «·ﬂ«„Ì—« √⁄·Ï Ê√”›·.
        currentY -= floatingJoystick.Vertical
                    * cameraSensitivity
                    * Time.deltaTime;

        // „‰⁄ «·ﬂ«„Ì—« „‰ «·«‰ﬁ·«».
        currentY = Mathf.Clamp(currentY, YMin, YMax);

        // Ê÷⁄ «·ﬂ«„Ì—« Œ·› «·Âœ›.
        Vector3 direction = new Vector3(
            0f,
            0f,
            -cameraDistance
        );

        // Õ”«» œÊ—«‰ «·ﬂ«„Ì—«.
        Quaternion rotation = Quaternion.Euler(
            currentY,
            currentX,
            0f
        );

        //  Õ—Ìﬂ «·ﬂ«„Ì—« ÕÊ· «··«⁄».
        transform.position =
            lookAt.position + rotation * direction;

        // Ã⁄· «·ﬂ«„Ì—«  ‰Ÿ— ≈·Ï «·Âœ›.
        transform.LookAt(lookAt.position);
    }
}