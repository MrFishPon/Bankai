using UnityEngine;

public class SystemHP : MonoBehaviour
{
    [SerializeField] private int hp = 100;

    public void GetDmg(int dmg)
    {
        hp = hp - dmg;

        if (hp <= 0) 
            Destroy(gameObject);

    }
    



}
