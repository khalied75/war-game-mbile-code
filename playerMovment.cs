using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class playerMovment : MonoBehaviour
{

   

    [Header("plyayer health things")]
    private float playerHealth = 1000f;
    private float presentHealth;
    [SerializeField]
    private healthbar Healthbar;
    [Header("control player")]
    public float speed;
    public float CurrentPlayerSpeed;
    public float playerSpring=3f;
    private float currentPlayerSpring=0;
    [Header("player Camra")]
    [SerializeField]
    private Transform playerCamra;
    
    [Header("player jumping and volicty")]
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private float turnCalmtime = 0.1f;
    float turncalmvolicty;
    private Vector3 Moveplayer;
    private CharacterController characterController;
    private float gravity=-9.8f;
    [SerializeField]
    private float surfeDistance;
    private Vector3 veolicty;
    private bool onSurface;
    [SerializeField]
    private Transform SurfaceCheck;
    [SerializeField]
    private LayerMask surfaceLayer;
    [SerializeField]
    private float Height=3f;



    [Header("mobile input")]
    public bool mobileInput;
    public FixedJoystick joystick;
    public FixedJoystick Sprintjoystick;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        // Cursor.lockState = CursorLockMode.Locked;

        animator = GetComponent<Animator>();

        presentHealth = playerHealth;
        Healthbar.GiveFullHealth(presentHealth);
    }

    void Update()
    {
        GravityFun();
        Jump();

        // «·„Ê»«Ì·
        if (mobileInput == true)
        {
            if (Sprintjoystick != null &&
                Sprintjoystick.Direction.magnitude > 0.1f &&
                onSurface)
            {
                Sprit();
            }
            else
            {
                move();
            }
        }

        // «·ﬂ„»ÌÊ —
        else
        {
            if (Input.GetKey(KeyCode.LeftShift) &&
                (Input.GetKey(KeyCode.W) ||
                 Input.GetKey(KeyCode.UpArrow)) &&
                onSurface)
            {
                Sprit();
            }
            else
            {
                move();
            }
        }
    }

    private void GravityFun()
    {
        onSurface = Physics.CheckSphere(
            SurfaceCheck.position,
            surfeDistance,
            surfaceLayer
        );

        if (onSurface && veolicty.y < 0.1f)
        {
            veolicty.y = -2f;
        }

        Debug.Log(onSurface);

        veolicty.y += gravity * Time.deltaTime;

        characterController.Move(
            veolicty * Time.deltaTime
        );
    }

    private void move()
    {
        if (mobileInput == true)
        {
            Moveplayer = Vector3.zero;

            Moveplayer.x = joystick.Horizontal;
            Moveplayer.z = joystick.Vertical;

            if (Moveplayer.magnitude > 0.1f)
            {
                animator.SetBool("walk", true);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", false);

                animator.SetBool("idleAim", false);

                float targetAngle =
                    Mathf.Atan2(Moveplayer.x, Moveplayer.z) *
                    Mathf.Rad2Deg +
                    playerCamra.eulerAngles.y;

                float angle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref turncalmvolicty,
                    turnCalmtime
                );

                transform.rotation =
                    Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection =
                    Quaternion.Euler(0f, targetAngle, 0f) *
                    Vector3.forward;

                characterController.Move(
                    moveDirection.normalized *
                    Time.deltaTime *
                    speed
                );

                CurrentPlayerSpeed = speed;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", true);
                animator.SetBool("AImWalk", false);

                CurrentPlayerSpeed = 0f;
            }
        }
        else
        {
            Moveplayer = Vector3.zero;

            Moveplayer.x = Input.GetAxis("Horizontal");
            Moveplayer.z = Input.GetAxis("Vertical");

            if (Moveplayer.magnitude > 0.1f)
            {
                animator.SetBool("walk", true);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", false);

                animator.SetBool("idleAim", false);

                float targetAngle =
                    Mathf.Atan2(Moveplayer.x, Moveplayer.z) *
                    Mathf.Rad2Deg +
                    playerCamra.eulerAngles.y;

                float angle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref turncalmvolicty,
                    turnCalmtime
                );

                transform.rotation =
                    Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection =
                    Quaternion.Euler(0f, targetAngle, 0f) *
                    Vector3.forward;

                characterController.Move(
                    moveDirection.normalized *
                    Time.deltaTime *
                    speed
                );

                CurrentPlayerSpeed = speed;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", true);
                animator.SetBool("AImWalk", false);

                CurrentPlayerSpeed = 0f;
            }
        }
    }

    private void Sprit()
    {
        if (mobileInput == true)
        {
            Moveplayer = Vector3.zero;

            Moveplayer.x = Sprintjoystick.Horizontal;
            Moveplayer.z = Sprintjoystick.Vertical;

            if (Moveplayer.magnitude > 0.1f)
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", true);
                animator.SetBool("Idle", false);
                animator.SetBool("idleAim", false);

                float targetAngle =
                    Mathf.Atan2(Moveplayer.x, Moveplayer.z) *
                    Mathf.Rad2Deg +
                    playerCamra.eulerAngles.y;

                float angle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref turncalmvolicty,
                    turnCalmtime
                );

                transform.rotation =
                    Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection =
                    Quaternion.Euler(0f, targetAngle, 0f) *
                    Vector3.forward;

                characterController.Move(
                    moveDirection.normalized *
                    Time.deltaTime *
                    playerSpring * 2
                );

                CurrentPlayerSpeed = playerSpring;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", true);

                currentPlayerSpring = 0f;
            }
        }
        else
        {
            Moveplayer = Vector3.zero;

            Moveplayer.x = Input.GetAxis("Horizontal");
            Moveplayer.z = Input.GetAxis("Vertical");

            if (Moveplayer.magnitude > 0.1f)
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", true);
                animator.SetBool("Idle", false);
                animator.SetBool("idleAim", false);

                float targetAngle =
                    Mathf.Atan2(Moveplayer.x, Moveplayer.z) *
                    Mathf.Rad2Deg +
                    playerCamra.eulerAngles.y;

                float angle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref turncalmvolicty,
                    turnCalmtime
                );

                transform.rotation =
                    Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection =
                    Quaternion.Euler(0f, targetAngle, 0f) *
                    Vector3.forward;

                characterController.Move(
                    moveDirection.normalized *
                    Time.deltaTime *
                    playerSpring *2
                );

                CurrentPlayerSpeed = playerSpring;
            }
            else
            {
                animator.SetBool("walk", false);
                animator.SetBool("Runing", false);
                animator.SetBool("Idle", true);

                currentPlayerSpring = 0f;
            }
        }
    }

    private void Jump()
    {
        if (CrossPlatformInputManager.GetButton("jump") && onSurface)
        {
            animator.SetBool("walk", false);
            animator.SetTrigger("Jump");
            animator.SetBool("Idle", false);

            veolicty.y =
                Mathf.Sqrt(Height * -2f * gravity);
        }
        else
        {
            animator.ResetTrigger("Jump");
        }
    }

    public void playerhitdamge(float takedamge)
    {
        presentHealth -= takedamge;

        Healthbar.setHealth(presentHealth);

        if (presentHealth <= 0)
        {
            playerdie();
        }
    }

    private void playerdie()
    {
        Cursor.lockState = CursorLockMode.None;
        Destroy(gameObject);
    }
}