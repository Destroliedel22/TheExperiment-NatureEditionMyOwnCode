using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodVial : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerHealth PH = other.GetComponent<PlayerHealth>();
            if(PH.Phealth != 100)
            {
                PH.Phealth += 50;
            }

            if(PH.Phealth > 100)
            {
                PH.Phealth = 100;
            }

            Destroy(this.gameObject);
        }
    }
}
