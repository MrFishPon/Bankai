using UnityEngine;

[CreateAssetMenu(fileName = "GunConfig", menuName = "Scriptable Objects/GunConfig")]
public class GunConfig : ScriptableObject
{
    public float reloadTime = 1;
    public int maxAmmo = 20;
    public float shotingRate = 0.2f;
    public int curentAmmo;
    public bool canPressed = false;
    public float lengthRay = 10;
    public int dmg = 10;
    public int fullAmmo = 100;
}
