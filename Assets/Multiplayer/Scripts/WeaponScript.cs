using System;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{

    public float damage = 25f;
    public float range = 100f;
    public float fireCooldown = 4f; 
    public float impactForce = 30f;
    public Transform flashPoint;
    public GameObject shootflash;
    public Camera fpsCam;
    public GameObject impact_effect;

    private float nextTimeToFire = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0) && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireCooldown;
            FireWeapon();
        }

    }

    private void FireWeapon()
    {
        GameObject shootGO = Instantiate(shootflash, flashPoint.position, flashPoint.rotation, flashPoint);
        
        Destroy(shootGO, 2f);

        RaycastHit hit;
        if(Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Debug.Log("hit");

            MultiplayerNetwork target = hit.collider.GetComponentInParent<MultiplayerNetwork>();
            if (target != null)
            {
                target.TakeDamage(Mathf.RoundToInt(damage));
            }

            if(hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }
            GameObject impactGO = Instantiate(impact_effect, hit.point, Quaternion.LookRotation(hit.normal));

            if (target != null)
            {
                ParticleSystem[] particles = impactGO.GetComponentsInChildren<ParticleSystem>();

                foreach (ParticleSystem particle in particles)
                {
                    var main = particle.main;
                    main.startColor = Color.red;
                }
            }

            Destroy(impactGO, 2f);

        }
    }
}
