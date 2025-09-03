using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HoldWeapon : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("RHand"))
        {
            GameObject Relaxed = other.gameObject.transform.GetChild(2).gameObject;
            GameObject HoldGun = other.gameObject.transform.GetChild(3).gameObject;
            GameObject Closed = other.gameObject.transform.GetChild(4).gameObject;

            if(this.gameObject.CompareTag("Gun"))
            {
                Relaxed.SetActive(false);
                HoldGun.SetActive(true);
            }

            if (this.gameObject.CompareTag("Hammer") || this.gameObject.CompareTag("Greatsword"))
            {
                Relaxed.SetActive(false);
                Closed.SetActive(true);
            }
        }
        else if(other.CompareTag("LHand"))
        {
            GameObject Relaxed = other.gameObject.transform.GetChild(3).gameObject;
            GameObject HoldGun = other.gameObject.transform.GetChild(4).gameObject;
            GameObject Closed = other.gameObject.transform.GetChild(5).gameObject;
            if (this.gameObject.CompareTag("Gun"))
            {
                Relaxed.SetActive(false);
                HoldGun.SetActive(true);
            }

            if (this.gameObject.CompareTag("Hammer") || this.gameObject.CompareTag("Greatsword"))
            {
                Relaxed.SetActive(false);
                Closed.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RHand"))
        {
            GameObject Relaxed = other.gameObject.transform.GetChild(2).gameObject;
            GameObject HoldGun = other.gameObject.transform.GetChild(3).gameObject;
            GameObject Closed = other.gameObject.transform.GetChild(4).gameObject;

            if (this.gameObject.CompareTag("Gun"))
            {
                Relaxed.SetActive(true);
                HoldGun.SetActive(false);
            }

            if (this.gameObject.CompareTag("Hammer") || this.gameObject.CompareTag("Greatsword"))
            {
                Relaxed.SetActive(true);
                Closed.SetActive(false);
            }
        }
        else if (other.CompareTag("LHand"))
        {
            GameObject Relaxed = other.gameObject.transform.GetChild(3).gameObject;
            GameObject HoldGun = other.gameObject.transform.GetChild(4).gameObject;
            GameObject Closed = other.gameObject.transform.GetChild(5).gameObject;
            if (this.gameObject.CompareTag("Gun"))
            {
                Relaxed.SetActive(true);
                HoldGun.SetActive(false);
            }

            if (this.gameObject.CompareTag("Hammer") || this.gameObject.CompareTag("Greatsword"))
            {
                Relaxed.SetActive(true);
                Closed.SetActive(false);
            }
        }
    }
}