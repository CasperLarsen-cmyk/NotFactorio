using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RTSControls : MonoBehaviour
{
    public Transform hotbar;
    public GameObject[] structurePrefabs;
    int activeItem;

    public GameObject[] spawnPrefabs;
    public Color[] colors;
    
    void Start()
    {
        colors = new Color[hotbar.childCount];
        for (int i = 0; i < hotbar.childCount; i++) colors[i] = hotbar.GetChild(i).GetComponent<Image>().color;
        SetActiveItem(0);
    }

    void Update()
    {
        foreach (var key in Keyboard.current.allKeys)
        {
            if (!key.wasPressedThisFrame) continue;
            if (key.name.Length > 1) continue;

            if (key.name == "1") SetActiveItem(0);
            if (key.name == "2") SetActiveItem(1);
            if (key.name == "3") SetActiveItem(2);
            if (key.name == "4") SetActiveItem(3);
            if (key.name == "5") SetActiveItem(4);
            if (key.name == "6") SetActiveItem(5);
            if (key.name == "7") SetActiveItem(6);
            if (key.name == "8") SetActiveItem(7);
            if (key.name == "9") SetActiveItem(8);
            if (key.name == "0") SetActiveItem(9);
        }
    }

    public void OnMouseLeft(InputValue input)
    {
        if (input.Get() != null) return;
        var pos = GetTowerPos(out bool hit, out var tower);
        print(pos);
        print(hit);
        print(tower);

        if (hit)
        {
            var gridPos = tower.GridPosFromWorldPos(pos);
            int r = tower.resourceMap[gridPos.y][gridPos.x];

            GameObject go;
            switch (activeItem)
            {
                case 0:
                    if (r < 0) break;
                    go = SpawnObject(structurePrefabs[activeItem], tower.transform, pos);
                    go.GetComponent<Miner>().resource = Resources.I.resources[r];
                    break;
                default:
                    go = SpawnObject(structurePrefabs[activeItem], tower.transform, pos);
                    break;
            }
        }
    }

    Vector2 dragStart = Vector2.zero;
    public void OnMouseRight(InputValue input)
    {
        if (input.Get() == null)
        {
            if ((Mouse.current.position.value - dragStart).magnitude > Screen.dpi / 3) return;
            var pos = GetCursorWorldPos();
            TaskScheduler.I.ScheduleTask(new Task_Move(pos));
        }
        else
        {
            dragStart = Mouse.current.position.value;
        }
    }

    Vector3 GetCursorWorldPos()
    {
        var plane = new Plane(Vector3.up, new Vector3(0, 0, 0));
        var ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);
        plane.Raycast(ray, out var dist);
        return ray.GetPoint(dist);
    }

    Vector3 GetTowerPos(out bool hit, out TileGenerator tower)
    {
        var ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);
        var towers = FindObjectsByType<TileGenerator>();
        for (int i = 0; i < towers.Length; i++)
        {
            towers[i].GetComponent<Collider>().Raycast(ray, out var hitInfo, 1000);
            if (hitInfo.point.y >= -0.1)
            {
                hit = true;
                tower = towers[i];
                return hitInfo.point;
            }
        }

        hit = false;
        tower = null;
        return Vector3.zero;
    }

    GameObject SpawnObject(GameObject prefab, Transform parent, Vector3 worldPos)
    {
        var structure = Instantiate(prefab);
        structure.transform.SetParent(parent, true);
        structure.transform.SetLocalPositionAndRotation(parent.InverseTransformPoint(Vector3Int.FloorToInt(worldPos) + new Vector3(0.5f, 0, 0.5f)), Quaternion.identity);
        return structure;
    }

    void SetActiveItem(int index)
    {
        for (int i = 0; i < hotbar.childCount; i++)
        {
            Color col;
            if (i == index) col = Color.white;
            else col = Color.grey;

            hotbar.GetChild(i).GetComponent<Image>().color = colors[i] * col;
        }

        activeItem = index;
    }
}
