using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    GunManager gunManager;
    public EnemyManager enemyManager;

    private void Awake()
    {
        gunManager = FindObjectOfType<GunManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            PlayerHealth PH = other.gameObject.GetComponent<PlayerHealth>();
            if(PH.Pshield <= 0)
            {
                PH.Phealth -= enemyManager.Dmg;
            }
            else
            {
                PH.Pshield -= enemyManager.Dmg;
                if(PH.Pshield < 0)
                {
                    PH.Pshield += PH.Phealth;
                }
            }
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyManager EM = other.GetComponent<EnemyManager>();
            EM.Ehealth -= gunManager.Dmg;
        }

        if (!other.CompareTag("Gun"))
        {
            Destroy(gameObject);
        }
    }
}
