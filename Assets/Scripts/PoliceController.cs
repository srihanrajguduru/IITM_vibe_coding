using UnityEngine;
using UnityEngine.AI;

public class PoliceController : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;
    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (isChasing)
        {
            agent.SetDestination(player.position);
        }
    }

    public void StartChase()
    {
        isChasing = true;
    }

    public void EndChase()
    {
        isChasing = false;
        agent.ResetPath();
    }
}
