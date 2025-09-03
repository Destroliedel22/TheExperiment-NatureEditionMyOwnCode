using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DMGBoost : MonoBehaviour
{
    public int BuffAmount;
    [SerializeField] private float buffTime;
    private bool buffActivated = false;

    GunManager GM;
    MeleeDmg MDH;
    MeleeDmg MDG;

    private void Awake()
    {
        GM = FindObjectOfType<GunManager>();
        MDH = FindObjectOfType<MeleeDmg>();
        MDG = FindObjectOfType<MeleeDmg>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !buffActivated)
        {
            StartCoroutine(BuffTime());
            buffActivated = true;
            this.gameObject.GetComponent<MeshRenderer>().enabled = false;
        }
    }

    IEnumerator BuffTime()
    {
        GM.Dmg *= BuffAmount;
        MDH.Dmg *= BuffAmount;
        MDG.Dmg *= BuffAmount;

        yield return new WaitForSeconds(buffTime);

        Debug.Log("buff done");

        GM.Dmg /= BuffAmount;
        MDH.Dmg /= BuffAmount;
        MDG.Dmg /= BuffAmount;

        buffActivated = false;
        Destroy(this.gameObject);
    }
}
