using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

            UpdateUI();
        }
        //GetComponent<RawImage>().texture
    }

    TextMeshProUGUI tmPro;
    public void Config(Resource resource)
    {
        this.resource = resource;
        inventory.slots.Clear();
        inventory.AddSlot(resource);

        //indicator.material.color = resource.mapColor;
        for (int i = 0; i < panelIn.childCount; i++) Destroy(panelIn.GetChild(i).gameObject);
        for (int i = 0; i < panelOut.childCount; i++) Destroy(panelOut.GetChild(i).gameObject);

        var tmp = Instantiate(UISlotPrefab, panelOut);
        var pic = tmp.transform.GetChild(0).GetComponent<Image>();
        tmPro = tmp.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        
        pic.sprite = resource.icon;
        tmPro.text = "0/" + resource.maxStack;
    }

    public void UpdateUI()
    {
        var s = inventory.slots[0];
        if (s.count_arriving == 0) tmPro.text = s.count_current + "/" + resource.maxStack;
        else tmPro.text = s.count_current + "+" + s.count_arriving + "/" + resource.maxStack;
    }
}
