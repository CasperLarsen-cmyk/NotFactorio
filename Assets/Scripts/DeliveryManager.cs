using System;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    int activeID = 0;
    public Delivery[] deliveries;
    Delivery del;
    Inventory inventory;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        SetRequest(0);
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
            SetRequest(activeID + 1);
        }
    }

    void SetRequest(int deliverId)
    {
        activeID = deliverId;
        del = deliveries[activeID];
        Slot[] slots = new Slot[del.items.Length];
        print("New Delivery:");
        for (int i = 0; i < slots.Length; i++)
        {
            var item = Items.I.GetItemByName(del.items[i]);
            print(item.Name);
            slots[i] = new Slot(item, del.itemQuant[i], del.itemQuant[i]);
        }
        inventory.SetSlots(slots);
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