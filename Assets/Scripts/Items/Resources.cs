using System;
using UnityEngine;

public class Resources : MonoBehaviour
{
    public Resource[] resources;

    static Resources _i;
    public static Resources I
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

    public void Awake()
    {
        I = this;
        for (int i = 0; i < resources.Length; i++)
        {
            resources[i].ID = i;
        }
    }
}


[Serializable]
public class Resource : Item
{
    public Color mapColor;
    public float spawnBias;
    public float mapOffset;
    public float mapScale;
    public int mapLayers = 1;
    public float miningTime;
}