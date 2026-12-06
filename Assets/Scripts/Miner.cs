using UnityEngine;

public class Miner : MonoBehaviour
{
    public Resource resource;
    public MeshRenderer indicator;
    public Transform panelIn;
    public Transform panelOut;
    public Transform arrow;
    public GameObject UISlotPrefab;

    Inventory inventory;
    float timer;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        Config(resource);
    }

    void Update()
    {
        if (inventory.slots[0].FreeSpace() > 0) timer += Time.deltaTime;
        if (timer > resource.miningTime)
        {
            timer -= resource.miningTime;
            inventory.slots[0].count_current += 1;
        }
        //GetComponent<RawImage>().texture
    }
    
    public void Config(Resource resource)
    {
        this.resource = resource;
        inventory.slots.Clear();
        inventory.AddSlot(resource, false, resource.miningTime);
        inventory.slots[0].config = Slot.CFG_PROVIDER;
    }
}
