using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class AInavigaition : MonoBehaviour
{
    [SerializeField] float speed = 5f;

    [SerializeField] float radius = 0.5f;

    [SerializeField] float chaseDistance = 10;

    [SerializeField] Transform player;

    [SerializeField] float updateRate = 0.2f;

    float timer = 0;

    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = speed;

        agent.stoppingDistance = radius;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
        {
            timer += Time.deltaTime;

            if (timer >= updateRate)
            {
                timer = 0f;

                agent.SetDestination(player.position);
            }
        }
        else
            agent.ResetPath();
    }
}
