using System.Collections;
using UnityEngine;

public class NPCAttack : MonoBehaviour
{
    [SerializeField] int dmg = 10;

    private bool canAttack = true;

    [SerializeField] float coolDown = 3f;
    
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SystemHP hp = other.gameObject.GetComponent<SystemHP>();
            if(hp != null)
            {
                if (canAttack == true)
                {
                    hp.GetDmg(dmg);
                    StartCoroutine(AttackCooldown());
                }
            }
        }
    }
    IEnumerator AttackCooldown()
    {
        canAttack = false;

        yield return new WaitForSeconds(coolDown);

        canAttack = true;
    }
}
