using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PickupDrop : MonoBehaviour
{
    private int Randomizer;

    public EnemyManager EM;

    private bool pickUpDropped;

    public GameObject BloodVial;
    public GameObject DmgBoost;

    private void Start()
    {
        EM = this.gameObject.GetComponent<EnemyManager>();
    }

    private void FixedUpdate()
    {
        if(EM.Ehealth <= 0 && !pickUpDropped)
        {
            Randomizer = Random.Range(0, 100);

            //spawn item pickups here
            if(Randomizer > 60 && Randomizer <= 80)
            {
                Instantiate(BloodVial, transform.position, transform.rotation);
                pickUpDropped = true;
            }
            else if (Randomizer > 80 && Randomizer <= 100)
            {
                Instantiate(DmgBoost, transform.position, transform.rotation);
                pickUpDropped = true;   
            }
            else
            {
                pickUpDropped = true;
            }
        }
    }
}
