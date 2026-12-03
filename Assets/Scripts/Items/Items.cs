using System;
using System.Collections.Generic;
using UnityEngine;

public class Items : MonoBehaviour
{
    static Items _i;

    public static Items I
    {
        get { return _i; }
        set
        {
            if (_i == null) _i = value;
            else
            {
                Debug.Log("Attempted creation of multiple " + _i.GetType().FullName + " Classes");
                Destroy(value);
            }
        }
    }

    public Item[] items;
    Dictionary<string, Item> itemDict = new();

    public void Awake()
    {
        I = this;
        for (int i = 0; i < items.Length; i++)
        {
            items[i].ID = i;
            itemDict.Add(items[i].Name, items[i]);
        }
    }

    public Item GetItemByName(string name)
    {
        itemDict.TryGetValue(name, out var item);
        return item;
    }
}

[Serializable]
public class Item
{
    [NonSerialized]
    public int ID;
    public string Name;
    public Sprite icon;
    public int maxStack = 40;
}