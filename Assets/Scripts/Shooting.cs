using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{
    [Header("gun")]

    [SerializeField] GunConfig[] gunsConfigs;
    GunConfig curentGun;


    [SerializeField] GameObject bullet;

    [SerializeField] bool isReloading = false;
    [SerializeField] bool canShoot = true;
    bool isShooting = false;

    [SerializeField] Camera mainCamera;
    [SerializeField] GameObject gunPoint;

    [SerializeField] LayerMask layer;

    [SerializeField] TMP_Text shopText;

    [SerializeField] CameraController cameraController; 

    void Start()
    {
        

        curentGun = gunsConfigs[0];

        foreach (var gun in gunsConfigs)
        {
            if (gun == null) continue;

            gun.curentAmmo = gun.maxAmmo;

            gun.fullAmmo = gun.maxFullAmmo;
        }

        
        mainCamera = Camera.main;
        UpdateUI();
    }
    private void Update()
    {
        if (isShooting)
        {
            if(canShoot && curentGun.curentAmmo > 0 && !isReloading)
            {
                if (canShoot && curentGun.curentAmmo > 0)
                {
                    RayShoot();
                    curentGun.curentAmmo--;
                    //cameraController.Recoil(1 , 1 );
                    UpdateUI();
                    if (curentGun.canPressed)
                    {
                        StartCoroutine(ShootRate());
                    }
                    else
                        canShoot = false;
                }
            }
        }
        else
            canShoot = true;
    }
    public void Shoot(InputAction.CallbackContext context)
    {
        if (context.performed)
            isShooting = true;
        else if(context.canceled)
            isShooting= false;
    }

    public void FirstGun(InputAction.CallbackContext context)
    {
        curentGun = gunsConfigs[0];
        UpdateUI();
    }
    public void SecondtGun(InputAction.CallbackContext context)
    {
        curentGun = gunsConfigs[1];
        UpdateUI();
    }
    public void Knife(InputAction.CallbackContext context)
    {

        UpdateUI();
    }
    public void Grenade(InputAction.CallbackContext context)
    {

        UpdateUI();
    }

    public void Reload(InputAction.CallbackContext context)
    {
        if (context.performed && !isReloading && curentGun.fullAmmo > 0)
        {
            StartCoroutine(ReloadTime());
        }
    }
    IEnumerator ShootRate()
    {
        canShoot = false;    

        yield return new WaitForSeconds(curentGun.shotingRate);

        canShoot = true;
    }
    IEnumerator ReloadTime()
    {
        GunConfig gunSettings = curentGun;

        canShoot = false;

        isReloading = true;

        yield return new WaitForSeconds(curentGun.reloadTime);

        if(gunSettings == curentGun)
        {
            int needAmmo = curentGun.maxAmmo - curentGun.curentAmmo;

            if (curentGun.fullAmmo >= needAmmo)
            {
                curentGun.fullAmmo -= needAmmo;
                curentGun.curentAmmo = curentGun.maxAmmo;
            }
            else
            {
                curentGun.curentAmmo += curentGun.fullAmmo;
                curentGun.fullAmmo = 0;
            }

            Debug.Log("Full ammo: " + curentGun.fullAmmo);


            UpdateUI();
        }

        isReloading = false;

        canShoot = true;
    }

    void UpdateUI()
    {
        Debug.Log("StartRenderUI");
        Debug.Log(curentGun.curentAmmo.ToString());
        Debug.Log(curentGun.maxAmmo.ToString());
        Debug.Log(curentGun.fullAmmo.ToString());

        shopText.text = curentGun.curentAmmo.ToString() + "/" + curentGun.maxAmmo.ToString() + " " + curentGun.fullAmmo.ToString();

        Debug.Log("ENDRenderUI");
    }

    private void RayShoot()
    {
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);

        RaycastHit hit;

        Quaternion rotation = Quaternion.LookRotation(ray.direction) * Quaternion.Euler(90, 0 ,0);

        Instantiate(bullet, gunPoint.transform.position, rotation);

        if (Physics.Raycast(ray , out hit , curentGun.lengthRay , layer))
        {
            SystemHP systemHP = hit.collider.GetComponent<SystemHP>();
            if (systemHP != null)
                systemHP.GetDmg(curentGun.dmg);
        }
    }

    private void OnDrawGizmos()
    {
        if (gunPoint == null || mainCamera == null || curentGun == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawRay(gunPoint.transform.position, mainCamera.transform.forward * curentGun.lengthRay);
    }
}
