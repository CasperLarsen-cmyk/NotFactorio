using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class TaskScheduler : MonoBehaviour
{
    static TaskScheduler _i;
    public static TaskScheduler I
    {
        get { return _i; }
        set
        {
            if (_i == null) _i = value;
            else
            {
                print("Attempted creation of multiple " + _i.GetType().FullName + " Classes");
                Destroy(value);
            }
        }
    }

    private void Awake()
    {
        I = this;
    }

    readonly List<Task> tasks = new();

    void Update()
    {
        if (tasks.Count == 0)
        {

        }
    }

    public Task GetTask(DroneController worker)
    {
        if (tasks.Count == 0) return null;

        print($"{worker.gameObject.name} is found a job");
        Task task = tasks[0];
        task.worker = worker;
        tasks.RemoveAt(0);
        return task;
    }

    public bool ScheduleTask(Task task)
    {
        tasks.Add(task);
        return true;
    }
}

abstract public class Task
{
    public DroneController worker;
    public Inventory destination;

    abstract public void Update();
}

class Task_Move : Task
{
    public Vector3 destWorld;

    public Task_Move(Vector3 dest)
    {
        destWorld = dest;
    }

    public override void Update()
    {
        if (!worker.nav.hasPath) worker.GoTo(destWorld);
        if (worker.AtDest()) {
            worker.TaskCompleted();
        }
    }
}

class Task_DeliverItem : Task
{
    public readonly int CAPABLE_Nothing     = 0b00000000;
    public readonly int CAPABLE_Transport   = 0b00000001;
    public readonly int CAPABLE_TransportB  = 0b00000010;

    Inventory source;
    int destinationSlot;
    int sourceSlot;

    public Task_DeliverItem(Inventory destination, int destinationSlot)
    {
        this.destination = destination;
        this.destinationSlot = destinationSlot;
        //this.source = source;// Find these *somehow*
        //this.sourceSlot = sourceSlot;
    }

    public Task_DeliverItem(Inventory destination, int destinationSlot, Inventory source, int sourceSlot)
    {
        this.destination = destination;
        this.destinationSlot = destinationSlot;
        this.source = source;
        this.sourceSlot = sourceSlot;
    }

    int carrying;
    int carryMax = 6;

    const int PH_PICKUP = 1;
    const int PH_DELIVER = 2;

    int PH;

    public override void Update()
    {
        switch (PH)
        {
            case 0:
                worker.GoTo(source.transform.position);
                destination.slots[destinationSlot].scheduled = false;
                destination.slots[destinationSlot].count_arriving += carryMax;
                source.slots[sourceSlot].count_reserved += carryMax;
                PH++;
                break;
            case PH_PICKUP:
                if (worker.AtDest())
                {
                    carrying = Mathf.Min(source.slots[sourceSlot].count_current, carryMax);
                    source.slots[sourceSlot].count_current -= carrying;
                    source.slots[sourceSlot].count_reserved -= carryMax;
                    
                    worker.GoTo(destination.transform.position);
                    destination.slots[destinationSlot].count_arriving -= carryMax - carrying;
                    PH++;
                }
                else
                {
                    //Check obstructions or something
                }
                break;
            case PH_DELIVER:
                if (worker.AtDest())
                {
                    carrying = Mathf.Min(source.slots[sourceSlot].count_current, carryMax);
                    destination.slots[destinationSlot].count_current += carrying;
                    destination.slots[destinationSlot].count_arriving -= carrying;

                    PH++;
                }
                else
                {
                    //Check obstructions or something
                }
                break;
            default:
                worker.TaskCompleted();
                break;
        }
    }
}

class Task_MakeResource : Task
{
    public Task_MakeResource(Inventory destination, int id)
    {
        this.destination = destination;
        this.id = id;
    }

    int phase;
    int id;
    float timer;

    static readonly int phMOVE = 1;
    static readonly int phDRILL = 2;
    static readonly int phEND = 3;

    public override void Update()
    {
        Slot slot = destination.slots[id];
        if (phase == 0)
        {
            worker.GoTo(destination.transform.position);
            phase++;
        }
        if (phase == phMOVE)
        {
            if (worker.AtDest()) phase++;
            else
            {
                //Check obstructions or something
            }
        }
        if (phase == phDRILL)
        {
            worker.SetOutline(true);
            timer += Time.deltaTime;
            if(timer >= 1)
            {
                timer -= 0.2f;
                destination.slots[id].count_current++;
                if(slot.count_current + slot.count_arriving >= slot.itemMax) phase++;
            }
        }
        if (phase >= phEND)
        {
            slot.scheduled = false;
            worker.SetOutline(false);
            worker.TaskCompleted();
        }
    }
}

