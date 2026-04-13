using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class SystemHP : MonoBehaviour
{
    [SerializeField] private float hp = 100;

    [SerializeField] float maxHp = 100;

    [SerializeField] ImgsFillDynamic ui;

    public void GetDmg(int dmg)
    {
        hp = hp - dmg;
        if (ui != null)
        {
            float value = hp / maxHp;

            Debug.Log(value);

            ui.SetValue(value);
        }
     
        if (hp <= 0)
        Destroy(gameObject);

    }

    public void Start()
    {
        hp = maxHp; 

        if (ui != null)
        {
            ui.SetValue(hp / maxHp);
        }
    }


}
