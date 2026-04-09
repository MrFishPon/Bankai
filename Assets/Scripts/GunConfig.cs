using UnityEngine;

[CreateAssetMenu(fileName = "GunConfig", menuName = "Scriptable Objects/GunConfig")]
public class GunConfig : ScriptableObject
{
    public float reloadTime = 1;
    //max ammo = max in magazine 
    public int maxAmmo = 20;
    public float shotingRate = 0.2f;
    //curent ammo = curent ammo in magazine
    public int curentAmmo;
    public bool canPressed = false;
    public float lengthRay = 10;
    public int dmg = 10;
    //curent ammo pack
    public int fullAmmo = 100;
    public int maxFullAmmo = 100;

}
