
using UnityEngine;

public class BulletMoveForward : MonoBehaviour
{
    [SerializeField] string[] ignoresTags;

    [SerializeField] float timer = 5f;

    [SerializeField] float speedBullet = 100f; 
    void Update()
    {
        transform.Translate(Vector3.up * speedBullet * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        foreach(string tag in ignoresTags)
        {
            if (collision.gameObject.tag == tag) return;
        }
        Waiting();
      
    }

    void Waiting()
    {
        Destroy(gameObject);
    }

    private void Awake()
    {
        Invoke("Waiting", timer);
    }
}
