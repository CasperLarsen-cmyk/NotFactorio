using UnityEngine;
using UnityEngine.AI;

public class DroneController : MonoBehaviour
{
    static int ID = 0;

    public GameObject outline;
    public NavMeshAgent nav;
    Task task;

    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        gameObject.name = $"Drone_{ID,2}";
        ID++;
    }

    // Update is called once per frame
    void Update()
    {
        if (task == null) task = TaskScheduler.I.GetTask(this);
        if (task != null)
        {
            task.Update();
        }
    }

    public void GoTo(Vector3 pos)
    {
        nav.destination = pos;
    }

    public bool AtDest()
    {
        return nav.hasPath && nav.remainingDistance < nav.stoppingDistance || nav.pathStatus == NavMeshPathStatus.PathComplete && Vector3.Distance(nav.destination, transform.position) < 0.1f;
    }

    public void TaskCompleted()
    {
        nav.ResetPath();
        task = null;
    }

    public GameObject GetDestination()
    {
        if (task != null && task.destination != null) return task.destination.gameObject;
        return null;
    }
    
    public void SetOutline(bool active)
    {
        outline.SetActive(active);
    }
}
