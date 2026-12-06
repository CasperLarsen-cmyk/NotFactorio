using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public readonly List<Slot> slots = new();

    private void Update()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            if (slot.scheduled) continue;

            int req = slot.RequestAmount();
            if (req > 0)
            {
                TaskScheduler.I.ScheduleTask(new Task_DeliverItem(this, i));
                slot.scheduled = true;

                print($"Deliver {req} {slot.item.Name} please c:{slot.count_current} a:{slot.count_arriving} r:{slot.count_reserved}");
            }
        }
    }

    public void SetSlots(Slot[] slots, bool[] isInput = null, float time = 0)
    {
        this.slots.Clear();
        this.slots.AddRange(slots);

        ConfigUI(isInput, time);
    }

    public void AddSlot(Item item, bool isInput, float time)
    {
        slots.Add(new Slot(item));

        ConfigUI(null, time);
    }

    void ConfigUI(bool[] isInput = null, float time = 0)
    {
        var ui = transform.Find("UI_QuickInventory").GetComponent<InventoryUI>();
        if (ui) ui.Configure(this, isInput);
        if (ui && time > 0) ui.ConfigureTime(time);
    }
}

public class Slot
{
    public const int CFG_NONE        = 0b0000;
    public const int CFG_REQUESTER   = 0b0001;
    public const int CFG_PROVIDER    = 0b0010;
    public const int CFG_BUFFER      = 0b0011;

    public Item item;
    public int itemMax;
    public int count_current;
    public int count_arriving;
    public int count_reserved;
    public int config;
    public bool itemDestination = false;
    public bool scheduled;

    public Slot(Item item, int sizeOverride = 0, int config = CFG_NONE)
    {   
        this.item = item;
        if (sizeOverride > 0) this.itemMax = sizeOverride;
        else this.itemMax = item.maxStack;
        this.config = config;

        count_current = 0;
        count_arriving = 0;
        count_reserved = 0;
        scheduled = false;
    }

    public int RequestAmount()
    {
        if ((this.config & CFG_REQUESTER) == 0) return 0;
        return itemMax - count_current - count_arriving;
    }

    public int FreeSpace()
    {
        return itemMax - count_current - count_arriving;
    }

    public int Available()
    {
        return count_current - count_reserved;
    }
}