using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject UISlotPrefab;
    public Transform panelIn;
    public Transform panelOut;
    public Transform arrow;
    
    Inventory inventory;
    TextMeshProUGUI[] textFields;

    void Start()
    {
        
    }

    void Update()
    {
        if (gameObject.activeInHierarchy)
        {
            transform.eulerAngles = Camera.main.transform.eulerAngles;
            UpdateUI();
        }
    }

    public void Configure(Inventory inventory)
    {
        this.inventory = inventory;

        for (int i = 0; i < panelIn.childCount; i++) Destroy(panelIn.GetChild(i).gameObject);
        for (int i = 0; i < panelOut.childCount; i++) Destroy(panelOut.GetChild(i).gameObject);

        textFields = new TextMeshProUGUI[inventory.slots.Count];
        for (int i = 0; i < inventory.slots.Count; i++)
        {
            var tmp = Instantiate(UISlotPrefab, panelOut);
            var pic = tmp.transform.GetChild(0).GetComponent<Image>();
            pic.sprite = inventory.slots[i].item.icon;
            textFields[i] = tmp.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        }

        gameObject.SetActive(true);
    }

    private void UpdateUI()
    {
        for (int i = 0; i < inventory.slots.Count; i++)
        {
            var s = inventory.slots[i];
            textFields[i].text = s.count_current + "/" + s.itemMax;
        }
    }
}
