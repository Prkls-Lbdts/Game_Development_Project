using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerAbilities : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    private GameObject projectile;

    [SerializeField] GameObject shieldPrefab;
    private GameObject shield;

    private float shieldCooldown = 10.0f;
    private float shieldDuration = 5.0f;
    private bool shieldReady;

    private float dashCooldown = 3.0f;
    private float dashDistance = 8.0f;
    private bool dashReady;

    private Animator animator;
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        shieldReady = true;
        dashReady = true;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if(Physics.Raycast(ray, out hit))
            {
                Vector3 targetPos = hit.point;

                Vector3 adjustedPos = new Vector3(targetPos.x, transform.position.y, targetPos.z);
                Quaternion targetRot = Quaternion.LookRotation(adjustedPos - transform.position);
                transform.rotation = targetRot;

                projectile = Instantiate(projectilePrefab);
                projectile.transform.position = transform.TransformPoint(Vector3.forward * 1.5f);
                projectile.transform.rotation = transform.rotation;
            }
        }

        if(Input.GetKeyDown(KeyCode.Alpha2) && shieldReady)
        {
            shield = Instantiate(shieldPrefab);
            shield.transform.position = transform.position;
            shield.transform.parent = this.transform;
            StartCoroutine(DestroyShield());
        }

        if(Input.GetKeyDown(KeyCode.Alpha3) && dashReady)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            this.GetComponent<PointClickMovement>().dash = true;
            animator.SetBool("Dash", true);

            if(Physics.Raycast(ray, out hit))
            {
                Vector3 targetPos = hit.point;
                Vector3 adjustedPos = new Vector3(targetPos.x, transform.position.y, targetPos.z);
                Quaternion targetRot = Quaternion.LookRotation(adjustedPos - transform.position);
                transform.rotation = targetRot;

                RaycastHit hit1;
                if(Physics.Raycast(transform.position, transform.forward, out hit1, dashDistance))
                {
                    GameObject hitObject = hit1.transform.gameObject;
                    float distance = Vector3.Distance(transform.position, hit1.point);

                    audioSource.Play();

                    transform.DOMove(transform.position + transform.forward * distance, 0.25f, false);
                    StartCoroutine(DashAnimatorRestart());
                    StartCoroutine(DashCooldown()); 
                }
                else
                {
                    audioSource.Play();

                    transform.DOMove(transform.position + transform.forward * dashDistance, 0.25f, false);
                    StartCoroutine(DashAnimatorRestart());
                    StartCoroutine(DashCooldown());
                }
            }
        }
    }

    IEnumerator DestroyShield()
    {
        shieldReady = false;
        yield return new WaitForSeconds(shieldDuration);
        Destroy(shield);
        yield return new WaitForSeconds(shieldCooldown);
        shieldReady = true;
    }

    IEnumerator DashCooldown()
    {
        dashReady = false;
        yield return new WaitForSeconds(dashCooldown);
        dashReady = true;
    }

    IEnumerator DashAnimatorRestart()
    {
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("Dash", false);
    }
}
