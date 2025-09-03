using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandParenting : MonoBehaviour
{
    public GameObject MainWeapon;

    [SerializeField] private Collider triggerCollider;

    public Transform LHand;
    public Transform RHand;

    private bool pickedUp;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("LeftHand") && pickedUp == false)
        {
            MainWeapon.gameObject.transform.parent = LHand;
            pickedUp = true;
        }

        if(other.CompareTag("RightHand") && pickedUp == false)
        {
            MainWeapon.gameObject.transform.parent = RHand;
            pickedUp = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        MainWeapon.gameObject.transform.parent = null;
        pickedUp = false;
    }

    public void colliderDisable()
    {
        StartCoroutine(WaitToDisable());
    }

    IEnumerator WaitToDisable()
    {
        yield return new WaitForSeconds(1);
        triggerCollider.enabled = false;
    }
}
