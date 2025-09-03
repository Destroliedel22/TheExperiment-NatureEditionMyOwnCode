using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeDmg : MonoBehaviour
{
    public int Dmg;

    [SerializeField] private AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player") || !other.CompareTag("Gun")) 
        {
            if(!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyManager EM = other.GetComponent<EnemyManager>();
            EM.Ehealth -= Dmg;
        }
    }
}
