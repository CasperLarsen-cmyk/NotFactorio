using System.Collections.Generic;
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
            var ca = slot.count_current + slot.count_arriving;

            if (ca < slot.autoFill)
            {
                TaskScheduler.I.ScheduleTask(new Task_MakeResource(this, i));
                slot.scheduled = true;
            }
        }
    }

    public void SetSlots(Slot[] slots)
    {
        this.slots.Clear();
        this.slots.AddRange(slots);

        var ui = transform.Find("UI_QuickInventory");
        if (ui) ui.GetComponent<InventoryUI>().Configure(this);
    }

    public void AddSlot(Item item)
    {
        slots.Add(new Slot(item));
    }
}

public class Slot
{
    public Item item;
    public int itemMax;
    public int count_current;
    public int count_arriving;
    public int count_reserved;
    public int autoFill;
    public bool scheduled;

    public Slot(Item item, int sizeOverride = 0, int autoFill = 0)
    {   
        this.item = item;
        if (sizeOverride > 0) this.itemMax = sizeOverride;
        else this.itemMax = item.maxStack;
        this.autoFill = autoFill;

        count_current = 0;
        count_arriving = 0;
        count_reserved = 0;
        scheduled = false;
    }

    public int RequestAmount()
    {
        return autoFill - count_arriving - count_current;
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