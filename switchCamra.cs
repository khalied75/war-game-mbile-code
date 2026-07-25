using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class switchCamra : MonoBehaviour
{
    [Header("Camera to Assighn")]
    [SerializeField]
    private GameObject AimCam;
    [SerializeField]
    private GameObject Aimcanvs;
    [SerializeField]
    private GameObject ThirdPersonCam;
    [SerializeField]
    private GameObject ThirdPersonCanves;
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private playerMovment playerMovment;

    private void Update()
    {
        if (true)
            Controller();
    }
    private void Controller() 
    {

        if (playerMovment.mobileInput == true) 
        {

            if (CrossPlatformInputManager.GetButton("aim") &&  playerMovment.CurrentPlayerSpeed > 0.1f)
   
            {
                animator.SetBool("Idle", false);
                animator.SetBool("idleAim", true);
                animator.SetBool("AImWalk", true);
                animator.SetBool("walk", false);

                ThirdPersonCam.SetActive(false);
                ThirdPersonCanves.SetActive(false);
                AimCam.SetActive(true);
                Aimcanvs.SetActive(true);
            }
            else if (CrossPlatformInputManager.GetButton("aim"))
            {
                animator.SetBool("Idle", false);
                animator.SetBool("idleAim", true);
                animator.SetBool("AImWalk", false);
                animator.SetBool("walk", false);
                ThirdPersonCam.SetActive(false);
                ThirdPersonCanves.SetActive(false);
                AimCam.SetActive(true);
                Aimcanvs.SetActive(true);
            }
            else
            {
                animator.SetBool("Idle", true);
                animator.SetBool("idleAim", false);
                animator.SetBool("AImWalk", false);
                ThirdPersonCam.SetActive(true);
                ThirdPersonCanves.SetActive(true);
                AimCam.SetActive(false);
                Aimcanvs.SetActive(false);
            }
        }
        else if(playerMovment.mobileInput   == false)
        { 
        if ((Input.GetButton("Fire2") && Input.GetKey(KeyCode.W)) || Input.GetKey(KeyCode.UpArrow)
       )
        {
            animator.SetBool("Idle", false);
            animator.SetBool("idleAim", true);
            animator.SetBool("AImWalk", true);
            animator.SetBool("walk", false);

            ThirdPersonCam.SetActive(false);
            ThirdPersonCanves.SetActive(false);
            AimCam.SetActive(true);
            Aimcanvs.SetActive(true);
        }
        else if (Input.GetButton("Fire2"))
        {
            animator.SetBool("Idle", false);
            animator.SetBool("idleAim", true);
            animator.SetBool("AImWalk", false);
            animator.SetBool("walk", false);
            ThirdPersonCam.SetActive(false);
            ThirdPersonCanves.SetActive(false);
            AimCam.SetActive(true);
            Aimcanvs.SetActive(true);
        }
        else
        {
            animator.SetBool("Idle", true);
            animator.SetBool("idleAim", false);
            animator.SetBool("AImWalk", false);
            ThirdPersonCam.SetActive(true); 
            ThirdPersonCanves.SetActive(true);
            AimCam.SetActive(false);
            Aimcanvs.SetActive(false);
        }
        }
    }
}
