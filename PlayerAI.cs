using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class PlayerAI : MonoBehaviour
{
    [Header("Player animation and spark effect")]
    [SerializeField]
    private Animator _animator;


    [Header("Player Health and Damge")]
    [SerializeField]
    private float PlayerSpeed;
    [SerializeField]
    private float giveDAmge = 5f;
    private float Playerhealth = 120f;
    private float precentheath;
    [Header("Player things ")]
    [SerializeField]
    private ParticleSystem muzzlespacrk;
    [SerializeField]
    private NavMeshAgent PlayerAgent;
    [SerializeField]
    private Transform LookPoint;
    [SerializeField]
    private Transform EnamyBody;
    [SerializeField]
    private LayerMask EnamyLayer;
    [Header("Player shoting var ")]
    [SerializeField]
    private float timebtshoot;
    private bool previosulyshoot;
    [SerializeField]
    private Transform shootingRaycasrarea;
    [SerializeField]
    private Transform spawnpoint;
    [SerializeField]
    private Transform PlayerCharcter;
    [Header("Player state")]
    [SerializeField]
    private float VisionRaduis;
    [SerializeField]
    private float ShootingRAduis;
    [SerializeField]
    private bool EnamyInvisionRafius;
    public bool EnamyiherinShhotingRaduis;
    public bool isPlayer = false;
    [SerializeField]
    private ScoreMAnger scoreMAnger;
    [Header("SOUND EFFECT")]
    public AudioSource audioSource;
    public AudioClip ShoutingSound;
    public AudioClip relodgSound;

    private void Start()
    {
         
        precentheath = Playerhealth;
    }
    private void Awake()
    {
        PlayerAgent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        EnamyInvisionRafius = Physics.CheckSphere(transform.position, VisionRaduis, EnamyLayer);
        EnamyiherinShhotingRaduis = Physics.CheckSphere(transform.position, ShootingRAduis, EnamyLayer);
        if (EnamyInvisionRafius && !EnamyiherinShhotingRaduis) PruseEnamy();
        if (EnamyInvisionRafius && EnamyiherinShhotingRaduis) shootEnamy();
    }
    private void PruseEnamy()
    {
        PlayerAgent.isStopped = false;
        PlayerAgent.updateRotation = true;

        PlayerAgent.SetDestination(EnamyBody.position);

        _animator.SetBool("Shooting", false);
        _animator.SetBool("Runing", true);

        if (PlayerAgent.SetDestination(EnamyBody.position))
        {
            _animator.SetBool("Shooting", false);
            _animator.SetBool("Runing", true);
        }
        else
        {
            _animator.SetBool("Shooting", false);
            _animator.SetBool("Runing", false);
        }

    }
    private void shootEnamy()
    {

        PlayerAgent.isStopped = true;
        PlayerAgent.updateRotation = false;
        PlayerAgent.velocity = Vector3.zero;

        Vector3 direction = EnamyBody.position - transform.position;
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

            Ray ray = new Ray(shootingRaycasrarea.transform.position, shootingRaycasrarea.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, ShootingRAduis))
            {
                Enamy enamy = hit.collider.GetComponent<Enamy>();

                if (enamy != null)
                {
                    Debug.Log("damge enamy");
                    enamy.Enamyhitdamge(giveDAmge);

                }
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
    public void PlayeAirhitdamge(float takedamge)
    {
        precentheath -= takedamge;
        if (precentheath <= 0)
        {
            StartCoroutine(Respawn());
        }
    }
    private IEnumerator Respawn()
    {
        PlayerAgent.SetDestination(transform.position);
        PlayerSpeed = 0;
        ShootingRAduis = 0;
        VisionRaduis = 0;
        EnamyiherinShhotingRaduis = false;
        EnamyInvisionRafius = false;
        _animator.SetBool("Shooting", false);
        _animator.SetBool("Runing", false);
        _animator.SetBool("die", true);
        GetComponent<CapsuleCollider>().enabled = false;
        scoreMAnger.enamyKills += 1;
        PlayerPrefs.SetInt("EnemyKills", scoreMAnger.enamyKills);
        yield return new WaitForSeconds(5f);
        GetComponent<CapsuleCollider>().enabled =true;
        precentheath = 120;
        PlayerSpeed = 4f;
        ShootingRAduis = 18;
        VisionRaduis = 100;
        EnamyInvisionRafius = true;
        EnamyiherinShhotingRaduis = false;
        PlayerCharcter.position = spawnpoint.position;
        _animator.SetBool("die", false);
        _animator.SetBool("Runing", true);

        PruseEnamy();
    }
}
