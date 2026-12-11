using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;
public class WorldManagerScript : MonoBehaviour
{
    public PlayerManagerScript player;
    public List<List<Vector3Int>> villages = new List<List<Vector3Int>>();
    public List<string> villagename = new List<string>();
    public int vilcount;
    public List<List<Vector3Int>> forests = new List<List<Vector3Int>>();
    public int forcount;
    public Tilemap map;
    public int level;
    public TileBase houses;
    public TileBase trees;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gameObject.SendMessage("SetStuff",level);
        vilcount = 0;
        forcount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetStuff(int i)
    {
        if (i == 1)
        {
            SetVillages(new List<Vector3Int>(){
                new Vector3Int(8,7,-5),
                new Vector3Int(8,8,-5),
                new Vector3Int(8,9,-5),
                new Vector3Int(7,8,-5),
                new Vector3Int(6,9,-5)
            });
            SetVillageName("Pfaffenhofen");
            Debug.Log("in between");
            SetForests(new List<Vector3Int>(){
                new Vector3Int(23,1,-5),
                new Vector3Int(24,1,-5),
                new Vector3Int(25,1,-5),
                new Vector3Int(23,2,-5),
                new Vector3Int(24,2,-5)
            });
            Debug.Log("after");
        }
    }
    public void SetVillageName (string name)
    {
        villagename.Add(name);
    }
    public void SetVillages(List<Vector3Int> liste)
    {
        villages.Add(new List<Vector3Int>());
        for (int i = 0; i < liste.Count; i++)
        {
            villages[vilcount].Add(liste[i]);
            map.SetTile(liste[i],houses);
        }
        vilcount++;
    }
    public void SetForests(List<Vector3Int> liste)
    {
        Debug.Log("Forests");
        forests.Add(new List<Vector3Int>());
        Debug.Log("beforefor");
        for (int i = 0; i < liste.Count; i++)
        {
            Debug.Log("infor "+i);
            forests[forcount].Add(liste[i]);
            map.SetTile(liste[i],trees);
        }
        forcount++;
    }
}
