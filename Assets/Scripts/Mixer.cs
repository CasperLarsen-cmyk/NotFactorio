using System;
using UnityEngine;

public class Mixer : MonoBehaviour
{
    public MixerRecipe recipe;
    public Transform[] indicators;
    public Color[] indicatorColors;

    Inventory inventory;
    float timer;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        ConfigInventory();

        for (int i = 0; i < indicatorColors.Length; i++)
        {
            indicators[i].GetComponent<MeshRenderer>().material.color = indicatorColors[i];
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (recipe.CanRun(inventory)) timer += Time.deltaTime;
        if (timer > recipe.time)
        {
            timer -= recipe.time;
            recipe.Finish(inventory);
        }

        for (int i = 0; i < indicators.Length; i++)
        {
            Slot s = inventory.slots[i];
            float fill = (float)s.count_current / s.itemMax;
            Vector3 pos = new(0, fill - 1, 0);
            indicators[i].SetLocalPositionAndRotation(pos, Quaternion.identity);
        }
    }

    void ConfigInventory()
    {
        if (inventory == null) return;
        int inventorySlots = recipe.inputs.Length + recipe.outputs.Length;
        Slot[] slots = new Slot[inventorySlots];
        bool[] isInput = new bool[inventorySlots];

        int j = 0;
        for (int i = 0; i < recipe.inputs.Length; i++, j++)
        {
            var item = Items.I.GetItemByName(recipe.inputs[i]);
            slots[j] = new Slot(item);
            slots[j].config = Slot.CFG_REQUESTER;
            isInput[j] = true;
        }
        for (int i = 0; i < recipe.outputs.Length; i++, j++)
        {
            var item = Items.I.GetItemByName(recipe.outputs[i]);
            slots[j] = new Slot(item);
            slots[j].config = Slot.CFG_PROVIDER;
            isInput[j] = false;
        }
        inventory.SetSlots(slots, isInput, recipe.time);
    }
}

[Serializable]
public class MixerRecipe
{
    public string[] inputs;
    public int[] inputQuant;
    public string[] outputs;
    public int[] outputQuant;
    public float time;

    public bool CanRun(Inventory inventory)
    {
        bool r = true;
        for (int i = 0; i < inputQuant.Length; i++)
        {
            if (inventory.slots[i].count_current < inputQuant[i])
            {
                r = false;
                break;
            }
        }
        for (int i = 0; i < outputQuant.Length; i++)
        {
            if (inventory.slots[i + inputQuant.Length].FreeSpace() < outputQuant[i])
            {
                r = false;
                break;
            }
        }
        return r;
    }

    public void Finish(Inventory inventory)
    {
        for (int i = 0; i < inputQuant.Length; i++)
        {
            inventory.slots[i].count_current -= inputQuant[i];
        }
        for (int i = 0; i < outputQuant.Length; i++)
        {
            inventory.slots[i + inputQuant.Length].count_current += outputQuant[i];
        }
    }
}