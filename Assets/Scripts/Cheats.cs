using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cheats : MonoBehaviour
{
    static Cheats _i;
    public static Cheats I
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

    private void Awake()
    {
        I = this;
    }

    readonly List<Cheat> cheatList = new();

    private void Start()
    {
        cheatList.Add(new Cheat(CheatRegenTiles, "wdsss"));
        cheatList.Add(new Cheat(CheatPrintTiles, "wdwd"));
    }

    private void Update()
    {
        foreach(var key in Keyboard.current.allKeys)
        {
            if (!key.wasPressedThisFrame) continue;
            if (key.name.Length > 1) continue;

            foreach (Cheat cheat in cheatList)
            {
                cheat.Check(key.name[0]);
            }
        }
        //Old input system
        //for (int i = 0; i < Input.inputString.Length; i++)
        //{
        //    foreach (Cheat cheat in cheatList)
        //    {
        //        cheat.Check(Input.inputString[i]);
        //    }
        //}
    }

    public void AddCheat(Cheat cheat)
    {
        cheatList.Add(cheat);
    }

    private void CheatRegenTiles()
    {
        print("Regenerating terrain");
        foreach (var comp in FindObjectsByType<TileGenerator>()) comp.GenerateTiles(comp.AlternativeCombine);
    }

    private void CheatPrintTiles()
    {
        print("Printing tile info");
        var ent = FindAnyObjectByType<TileGenerator>();
        for (int y = 0; y < ent.resourceMap.Length; y++)
        {
            var str = "{";
            for (int x = 0; x < ent.resourceMap[y].Length; x++)
            {
                str += " " + ent.resourceMap[y][x] + ",";
            }
            str += "}";
            print(str);
        }
        foreach (var comp in FindObjectsByType<TileGenerator>()) comp.GenerateTiles(comp.AlternativeCombine);
    }
}

public class Cheat {
    public int codePos;
    public string code;
    public Action cheat;

    public void Check(char character)
    {
        //if (character == code[codePos]) Debug.Log(character + " == " + code[codePos] + " Pos: " + codePos);
        //else Debug.Log(character + " != " + code[codePos] + " Pos: " + codePos);

        if (character == code[codePos]) codePos++;
        else codePos = 0;

        if (codePos == code.Length)
        {
            codePos = 0;
            cheat();
        }
    }

    public Cheat(Action cheatAction, string codeSequence)
    {
        cheat = cheatAction;
        code = codeSequence;
    }
}