using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enamy : MonoBehaviour
{
    [Header("enamy animation and spark effect")]
    [SerializeField]
    private Animator _animator;  
  
   
    [Header("Enamy Health and Damge")]
    [SerializeField]
    private float EnamySpeed;
    [SerializeField]
    private  float giveDAmge = 5f;
    private float enamyhealth=120f;
    private float precentheath;
    [Header("Enamy things ")]
    [SerializeField]
    private ParticleSystem muzzlespacrk;
    [SerializeField]
    private NavMeshAgent EnamyAgent;
    [SerializeField]
    private Transform LookPoint;
    [SerializeField]
    private Transform PlayerBody;
    [SerializeField]
    private LayerMask PlayerLayer;
    [Header("enamy shoting var ")]
    [SerializeField]
    private float timebtshoot;
    private bool previosulyshoot;
    [SerializeField]
    private Transform shootingRaycasrarea;
    [SerializeField]
    private Transform spawnpoint;
    [SerializeField]
    private Transform enamyCharcter;
    [Header("Enamy state")]
    [SerializeField]
    private  float VisionRaduis;
    [SerializeField]
    private float ShootingRAduis;
    [SerializeField]
    private bool PlayerInvisionRafius;
    public bool PlayhherinShhotingRaduis;
    public bool isPlayer=false;
    [SerializeField]
    private ScoreMAnger scoreMAnger;
    [Header("SOUND EFFECT")]
    public AudioSource audioSource;
    public AudioClip ShoutingSound;
    public AudioClip relodgSound;
    private void Start()
    {
        precentheath = enamyhealth;
    }
    private void Awake()
    {
        EnamyAgent= GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        PlayerInvisionRafius = Physics.CheckSphere(transform.position, VisionRaduis, PlayerLayer);
        PlayhherinShhotingRaduis= Physics.CheckSphere(transform.position, ShootingRAduis, PlayerLayer);
        if (PlayerInvisionRafius && !PlayhherinShhotingRaduis) PrusePlayer();
        if (PlayerInvisionRafius && PlayhherinShhotingRaduis) shootPlayer(); 
    }
    private void PrusePlayer() 
    {
        EnamyAgent.isStopped = false;
        EnamyAgent.updateRotation = true;

        EnamyAgent.SetDestination(PlayerBody.position);

        _animator.SetBool("Shooting", false);
        _animator.SetBool("Runing", true);
        if (EnamyAgent.SetDestination(PlayerBody.position))
        {
            _animator.SetBool("Shooting",false);
            _animator.SetBool("Runing", true);
        }
        else 
        {
            _animator.SetBool("Shooting", false);
            _animator.SetBool("Runing",false);
        }

    }
    private void shootPlayer() 
    {
        EnamyAgent.isStopped = true;
        EnamyAgent.updateRotation = false;
        EnamyAgent.velocity = Vector3.zero;

        Vector3 direction = PlayerBody.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction.normalized);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                120f * Time.deltaTime
            );
        }

        if (!previosulyshoot)
        {
            muzzlespacrk.Play();
            audioSource.PlayOneShot(ShoutingSound);

            Vector3 targetPosition = PlayerBody.position + Vector3.up;

Vector3 rayDirection =
    (targetPosition - shootingRaycasrarea.position).normalized;

Ray ray = new Ray(
    shootingRaycasrarea.position,
    rayDirection
);


            if (Physics.Raycast(ray, out RaycastHit hit, ShootingRAduis))
            {
                if (isPlayer)
                {
                    playerMovment player =
                        hit.collider.GetComponentInParent<playerMovment>();

                    if (player != null)
                        player.playerhitdamge(giveDAmge*2);
                }
                    PlayerAI playerAI =
                        hit.collider.GetComponentInParent<PlayerAI>();

                    if (playerAI != null)
                        playerAI.PlayeAirhitdamge(giveDAmge);
            }

            _animator.SetBool("Shooting", true);
            _animator.SetBool("Runing", false);

            previosulyshoot = true;
            Invoke(nameof(ActiveShooting), timebtshoot);
        }

    }
    private void ActiveShooting() 
    {
        previosulyshoot = false;
    }
    public void Enamyhitdamge(float takedamge)
    {
        precentheath -= takedamge;
        if (precentheath <= 0)
        {
            StartCoroutine(Respawn());
        }
    }
    private IEnumerator Respawn()
    {
        EnamyAgent.SetDestination(transform.position);
        EnamySpeed = 0;
        ShootingRAduis = 0;
        VisionRaduis = 0;
        PlayhherinShhotingRaduis = false;
        PlayerInvisionRafius =false;
        _animator.SetBool("Shooting", false);
        _animator.SetBool("Runing", false);
        _animator.SetBool("die", true);
        scoreMAnger.kill += 1;
        PlayerPrefs.SetInt("Kills", scoreMAnger.kill);

        GetComponent<CapsuleCollider>().enabled = false;

        yield return new WaitForSeconds(5f);
        GetComponent<CapsuleCollider>().enabled =true;

        precentheath = 120;
        EnamySpeed = 4f;
        ShootingRAduis = 18;
        VisionRaduis = 100;
        PlayerInvisionRafius = true;
        PlayhherinShhotingRaduis = false;
        enamyCharcter.position = spawnpoint.position;
        _animator.SetBool("die",false);
        _animator.SetBool("Runing", true);

        PrusePlayer();
    }

}
