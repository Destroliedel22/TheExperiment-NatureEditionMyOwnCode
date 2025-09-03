using System.Collections;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] public int Dmg;
    public int maxAmmo;
    public int ammo;
    private bool ammoCooldown;

    [Header("Slide settings")]
    [SerializeField] private GameObject slide;

    [Header("Muzzle settings")]
    [SerializeField] private GameObject muzzle;
    [SerializeField] private GameObject Bullet;
    [SerializeField] private float forceAmount;

    [Header("Trigger settings")]
    [SerializeField] private GameObject trigger;
    [SerializeField] private float rotateTime;
    bool triggerRotated;

    [Header("Audio settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gunShot;
    [SerializeField] private AudioClip gunReloading;
    [SerializeField] private AudioClip gunEmpty;

    RaycastHit hit;

    [SerializeField] GameObject AMMO;

    private void Start()
    {
        triggerRotated = false;
    }

    private void Update()
    {
        AMMO.GetComponent<TMPro.TextMeshProUGUI>().text = ammo + "/" + maxAmmo;
    }

    public void Shoot()
    {
        if (ammo == 0)
        {
            audioSource.clip = gunEmpty;
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        //rotate the trigger and make the ammo count have 1 less
        if (ammoCooldown == false && ammo > 0)
        {
            audioSource.clip = gunShot;
            audioSource.Play();
            StartCoroutine(TriggerRotate());
            ammo--;
            GameObject bullet = Instantiate(Bullet, muzzle.transform.position, muzzle.transform.rotation);
            Rigidbody _rbBullet = bullet.GetComponent<Rigidbody>();
            _rbBullet.AddForce(transform.forward * forceAmount);
        }
    }

    public void SliderPushedBack()
    {
        audioSource.clip = gunReloading;
        audioSource.Play();
        ammo = maxAmmo;
    }

    IEnumerator TriggerRotate()
    {
        //rotates the trigger when you shoot
        if (triggerRotated == false)
        {
            trigger.transform.Rotate(0, 0, -30);
            triggerRotated = true;
            ammoCooldown = true;
        }
        yield return new WaitForSeconds(rotateTime);
        if (triggerRotated == true)
        {
            trigger.transform.Rotate(0, 0, 30);
            triggerRotated = false;
            ammoCooldown = false;
        }
    }

    public void OnLetGo()
    {
        gameObject.transform.position = gameObject.transform.parent.position;
        gameObject.transform.rotation = gameObject.transform.parent.rotation;
    }
}
