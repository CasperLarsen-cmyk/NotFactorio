using System;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    int activeID = 0;
    public Delivery[] deliveries;
    Delivery del;
    Inventory inventory;

    public GameObject winScreen;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        SetRequest(0);

        Cheats.I.AddCheat(new(SpawnDrones, "boop"));
    }

    void Update()
    {
        bool done = true;
        for (int i = 0; i < inventory.slots.Count; i++)
        {
            if (inventory.slots[i].count_current < inventory.slots[i].itemMax)
            {
                done = false;
                break;
            }
        }

        if (done)
        {
            for (int i = 0; i < del.rewardQuant; i++) Instantiate(del.reward);
            if (activeID + 1 < deliveries.Length)
            {
                SetRequest(activeID + 1);
            }
            else
            {
                winScreen.SetActive(true);
            }
        }
    }

    void SetRequest(int deliverId)
    {
        var drones = FindObjectsByType<DroneController>();
        print("Purged: " + TaskScheduler.I.PurgeDeliveriesTo(inventory).ToString() + " scheduled deliveries");
        foreach (DroneController drone in drones)
        {
            if (drone.GetDestination() == gameObject)
            {
                drone.TaskCompleted();
                print($"Cancelled {drone.name} delivery");
            }
        }

        activeID = deliverId;
        del = deliveries[activeID];
        Slot[] slots = new Slot[del.items.Length];
        bool[] isInput = new bool[del.items.Length];
        print("New Delivery:");
        for (int i = 0; i < slots.Length; i++)
        {
            var item = Items.I.GetItemByName(del.items[i]);
            print(item.Name);
            slots[i] = new Slot(item, del.itemQuant[i], Slot.CFG_REQUESTER);
            isInput[i] = true;
        }
        inventory.SetSlots(slots, isInput);
    }

    public void EndGame()
    {
        Application.Quit();
    }

    void SpawnDrones()
    {
        for (int i = 0; i < 8; i++) Instantiate(deliveries[0].reward);
    }
}

[Serializable]
public class Delivery
{
    public string[] items;
    public int[] itemQuant;
    public GameObject reward;
    public int rewardQuant;
}