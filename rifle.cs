using System.Collections;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
public class rifle : MonoBehaviour
{
    [Header("Rilfe")]
    [SerializeField]
    private Camera cam;
    private float GiveDamge = 10f;
    private float shootingRAnge = 100f;
    [SerializeField]
    private LayerMask layerMask;
    [SerializeField]
    private bool CanShoot;
    [SerializeField]
    private float Firechrage = 15f;
    [SerializeField]
    private float NextTimeShot = 0f;
    private int maximunAmunation = 20;
    private int mag = 20;
    private int presentAmunation = 20;
    private float realodingTime = 1.3f;
    private bool setRealoding = false;
    [Header("Player")]
    [SerializeField]
    private playerMovment playerMovment;
    [SerializeField]
    private Animator animator;
    [Header("Rifle Effect")]
    [SerializeField]
    private ParticleSystem MuzzleSparck;
    [SerializeField]
    private GameObject WoodEffect;
    [SerializeField]
    private GameObject gorceEffect;
    [Header("SOUND EFFECT")]
    public AudioSource audioSource;
    public AudioClip ShoutingSound;
    public AudioClip relodgSound;

    [Header("Player Rotation")]
    [SerializeField]
    private float rotationSpeed = 15f;
    [Header("Rifle Cameras")]
    [SerializeField]
    private Camera normalCam;

    [SerializeField]
    private Camera aimCam;
    private void Awake()
    {
        presentAmunation = maximunAmunation;
    }

    private void Start()
    {
        CanShoot = true;
    }

    private void Update()
    {
        if (setRealoding)
            return;

        if (presentAmunation <= 0)
        {
            StartCoroutine(realoding());
            return;
        }

        if (playerMovment.mobileInput == true)
        {
            bool shooting =
                CrossPlatformInputManager.GetButton("shoot");

            bool aiming =
                CrossPlatformInputManager.GetButtonDown("aim");

            // ⁄‰œ «·÷€ÿ ⁄·Ï Aim Ì·› Õ”» ﬂ«„Ì—« «·‹Aim
            if (aiming)
            {
                RotatePlayerToCamera(aimCam);
            }
            // ⁄‰œ «·ÿŒ »œÊ‰ Aim Ì·› Õ”» «·ﬂ«„Ì—« «·⁄«œÌ…
            else if (shooting)
            {
                RotatePlayerToCamera(normalCam);
            }

            if (shooting && Time.time >= NextTimeShot)
            {
                animator.SetBool("Fire", true);
                animator.SetBool("Idle", false);

                NextTimeShot = Time.time + 1f / Firechrage;

                shoot(aiming);
            }
            else if (shooting &&
                     playerMovment.CurrentPlayerSpeed > 0.1f)
            {
                animator.SetBool("Idle", false);
                animator.SetBool("FilreWalk", true);
            }
            else if (aiming)
            {
                animator.SetBool("Idle", false);
                animator.SetBool("walk", true);
                animator.SetBool("idleAim", true);
                animator.SetBool("FilreWalk", false);
                animator.SetBool("Relaoding", false);
            }
            else
            {
                animator.SetBool("Fire", false);
                animator.SetBool("Idle", true);
                animator.SetBool("FilreWalk", false);
                animator.SetBool("idleAim", false);
            }
        }
        else
        {
            bool shooting = Input.GetButton("Fire1");
            bool aiming = Input.GetButton("Fire2");

            // ⁄‰œ «·÷€ÿ ⁄·Ï Aim Ì·› Õ”» ﬂ«„Ì—« «·‹Aim
            if (aiming)
            {
                RotatePlayerToCamera(aimCam);
            }
            // ⁄‰œ «·ÿŒ »œÊ‰ Aim Ì·› Õ”» «·ﬂ«„Ì—« «·⁄«œÌ…
            else if (shooting)
            {
                RotatePlayerToCamera(normalCam);
            }

            if (shooting && Time.time >= NextTimeShot)
            {
                animator.SetBool("Fire", true);
                animator.SetBool("Idle", false);

                NextTimeShot = Time.time + 1f / Firechrage;

                shoot(aiming);
            }
            else if ((shooting && Input.GetKey(KeyCode.W)) ||
                     Input.GetKey(KeyCode.UpArrow))
            {
                animator.SetBool("Idle", false);
                animator.SetBool("FilreWalk", true);
            }
            else if (aiming)
            {
                animator.SetBool("Idle", false);
                animator.SetBool("walk", true);
                animator.SetBool("idleAim", true);
                animator.SetBool("FilreWalk", false);
                animator.SetBool("Relaoding", false);
            }
            else
            {
                animator.SetBool("Fire", false);
                animator.SetBool("Idle", true);
                animator.SetBool("FilreWalk", false);
                animator.SetBool("idleAim", false);
            }
        }
    }

    private void RotatePlayerToCamera(Camera selectedCamera)
    {
        if (selectedCamera == null)
            return;

        Vector3 cameraDirection =
            selectedCamera.transform.forward;

        // „‰⁄ «··«⁄» „‰ «·„Ì· ··√⁄·Ï Ê«·√”›·
        cameraDirection.y = 0f;

        if (cameraDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(cameraDirection);

            playerMovment.transform.rotation =
                Quaternion.Slerp(
                    playerMovment.transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
        }
    }

    private void shoot(bool aiming)
    {
        if (mag == 0)
        {
            // empty ammo
            return;
        }

        presentAmunation--;

        if (presentAmunation == 0)
        {
            mag--;
        }

        AmmoCounts.ammoCounts.UpdateTextAmmo(
            presentAmunation
        );

        AmmoCounts.ammoCounts.UpdateMag(mag);

        MuzzleSparck.Play();
        audioSource.PlayOneShot(ShoutingSound);

        // «Œ Ì«— «·ﬂ«„Ì—« Õ”» Õ«·… «·‹Aim
        Camera shootingCamera;

        if (aiming)
        {
            shootingCamera = aimCam;
        }
        else
        {
            shootingCamera = normalCam;
        }

        if (shootingCamera == null)
            return;

        Ray ray = new Ray(
            shootingCamera.transform.position,
            shootingCamera.transform.forward
        );

        RaycastHit hitinfo;

        bool physics = Physics.Raycast(
            ray,
            out hitinfo,
            shootingRAnge,
            layerMask
        );

        if (physics)
        {
            Object objects =
                hitinfo.transform.GetComponent<Object>();

            Enamy enamy =
                hitinfo.collider.transform.GetComponent<Enamy>();

            if (objects != null)
            {
                GameObject WoodGO = Instantiate(
                    WoodEffect,
                    hitinfo.point,
                    Quaternion.LookRotation(hitinfo.normal)
                );

                objects.objectHitDAmge(GiveDamge);

                Destroy(WoodGO, 1f);
            }
            else if (enamy != null)
            {
                enamy.Enamyhitdamge(GiveDamge);

                GameObject gorcego = Instantiate(
                    gorceEffect,
                    hitinfo.point,
                    Quaternion.LookRotation(hitinfo.normal)
                );

                Destroy(gorcego, 1f);
            }
        }
    }

    IEnumerator realoding()
    {
        playerMovment.speed = 0f;
        playerMovment.playerSpring = 0f;

        setRealoding = true;

        Debug.Log("Reloading");

        animator.SetBool("Relaoding", true);
        audioSource.PlayOneShot(relodgSound);

        yield return new WaitForSeconds(realodingTime);

        animator.SetBool("Relaoding", false);

        presentAmunation = maximunAmunation;

        playerMovment.speed = 3f;
        playerMovment.playerSpring = 3f;

        setRealoding = false;
    }
}
