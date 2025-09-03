using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int Phealth = 100;
    public int Pshield = 100;

    [SerializeField] GameObject HP;
    [SerializeField] GameObject Shield;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Phealth -= 10;
            Debug.Log(Phealth);
        }

        if (Phealth <= 0)
        {
            GetComponent<FadeIn>().FadeBegin();
        }



        HP.GetComponent<TMPro.TextMeshProUGUI>().text = Phealth + "%";
        Shield.GetComponent<TMPro.TextMeshProUGUI>().text = Pshield + "%";

    }
}
