using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;
public class WorldManagerScript : MonoBehaviour
{
    public GameObject train;
    public PlayerManagerScript player;
    public List<List<Vector3Int>> villages = new List<List<Vector3Int>>();
    public int[][] connections;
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
        SetStuff(level);
        vilcount = 0;
        forcount = 0;
        connections = new int[villages.Count][];
        for (int i = 0; i < connections.Length; i++)
        {
            connections[i] = new int[villages.Count];
            for (int o = 0; o < connections[i].Length; o++)
            {
                connections[i][o] = 0;
            }
        }
    }

    // Update is called once per frame
    void Update() 
    {
        for(int i = 0; i<player.routes.Count; i++)
        {
            if (player.routezustand[i] == 1)
            {
                GameObject newtrain = Instantiate (train,new Vector3(player.details.GetCellCenterWorld(player.routes[i][0]).x,player.details.GetCellCenterWorld(player.routes[i][0]).y,-6), Quaternion.Euler(0,0,0));
                TrainScript script = newtrain.GetComponent<TrainScript>();
                script.pos = i;
                player.routezustand[i] = 2;
            }
        }
    }
    public void SetConnection(int route)
    {
        connections[player.IsVillage(player.routes[route][0])][player.IsVillage(player.routes[route][player.routes[route].Count-1])] +=1;
        connections[player.IsVillage(player.routes[route][player.routes[route].Count-1])][player.IsVillage(player.routes[route][0])] +=1;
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
            //i will now do this looking weird so i can better graphically imagine it
            SetVillages(new List<Vector3Int>(){
                                            new Vector3Int(-17,-9,-5), new Vector3Int(-16,-9,-5), new Vector3Int(-15,-9,-5), new Vector3Int(-14,-9,-5),
                new Vector3Int(-18,-10,-5), new Vector3Int(-17,-10,-5), new Vector3Int(-16,-10,-5), new Vector3Int(-15,-10,-5), new Vector3Int(-14,-10,-5),new Vector3Int(-13,-10,-5),
                                            new Vector3Int(-17,-11,-5), new Vector3Int(-16,-11,-5),
                new Vector3Int(-20,-12,-5),new Vector3Int(-19,-12,-5),
                new Vector3Int(-21,-13,-5),new Vector3Int(-20,-9,-5)
            });
            SetVillageName("Fickenhof");
            SetVillages(new List<Vector3Int>(){
                                                                                                new Vector3Int(-13,11,-5),new Vector3Int(-14,11,-5),
                                           new Vector3Int(-11,10,-5), new Vector3Int(-12,10,-5), new Vector3Int(-13,10,-5),
                new Vector3Int(-10,9,-5), new Vector3Int(-11,9,-5)
            });
            SetVillageName("Großkotzenreuth");
            SetVillages(new List<Vector3Int>(){
                new Vector3Int(24,-6,-5),
                new Vector3Int(24,-7,-5),new Vector3Int(25,-7,-5),new Vector3Int(26,-7,-5),
                                                                  new Vector3Int(26,-8,-5),
            });
            SetVillageName("Petting");
            SetVillages(new List<Vector3Int>(){
                                        new Vector3Int(4,-13,-5),new Vector3Int(5,-13,-5),new Vector3Int(6,-13,-5),
                new Vector3Int(3,-14,-5),new Vector3Int(4,-14,-5),new Vector3Int(5,-14,-5),
                                        new Vector3Int(4,-15,-5),new Vector3Int(5,-15,-5),new Vector3Int(6,-15,-5),
                                                                new Vector3Int(5,-16,-5),new Vector3Int(6,-16,-5),
            });
            SetVillageName("Hodenhagen");
            SetVillages(new List<Vector3Int>(){
                                       new Vector3Int(4,0,-5),new Vector3Int(5,0,-5),new Vector3Int(6,0,-5),
                                                              new Vector3Int(5,-1,-5),
                                                              new Vector3Int(5,-2,-5),new Vector3Int(6,-2,-5),new Vector3Int(7,-2,-5),
                new Vector3Int(3,-3,-5),new Vector3Int(4,-3,-5),new Vector3Int(5,-3,-5),
            });
            SetVillageName("Kissing");
            Debug.Log("in between");
            SetForests(new List<Vector3Int>(){
                new Vector3Int(23,1,-5),
                new Vector3Int(24,1,-5),
                new Vector3Int(25,1,-5),
                new Vector3Int(23,2,-5),
                new Vector3Int(24,2,-5)
            });
            RandomWoods(10);
            Debug.Log("after");
        }
    }
    public void RandomWoods(int howmuch)
    {
        for (int i = 0; i < howmuch; i++)
        {
            Vector3Int where = new Vector3Int(Random.Range(-28,35),Random.Range(-18,16),-5);
            int many = Random.Range(3,12);
            List<Vector3Int> forest = new List<Vector3Int>();
            
            int oberstes = -1;
            int last = -1;
            Debug.Log("where1: "+where);
            if (player.IsVillage(where)==-1)
            {
                forest.Add(where);
                for (int o = 0; o<many+1;o++){
                    List<Vector3Int> to = new List<Vector3Int>() {new Vector3Int(where.x+1,where.y,where.z),new Vector3Int(where.x-1,where.y,where.z),new Vector3Int(where.x,where.y+1,where.z),new Vector3Int(where.x,where.y-1,where.z),new Vector3Int(100,100,100)};
                    if (last != -1)
                    {
                        to.Remove(to[last]);
                    }
                    int huhu = Random.Range(0,to.Count-1);
                    where = to[huhu];
                    Debug.Log("where2: "+where);
                    if (where != new Vector3Int(100,100,100) && player.IsVillage(where)==-1)
                    {
                        forest.Add(where);
                        last = huhu;
                        Debug.Log("where3: "+where);
                    }
                }
            }
            SetForests(forest);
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
    
    public int CalculatePassengers(int route)
    {
        int vil1 = player.IsVillage(player.routes[route][0]);
        int vil2 = player.IsVillage(player.routes[route][player.routes[route].Count-1]);
        if (vil1 != vil2)
        {
            return Mathf.RoundToInt((((villages[vil1].Count*1f) / (villages[vil2].Count*1f)) * 5f)/(connections[vil1][vil2] * 1f));
        }
        else
        {
            return 0;
        }
    }
    //for the other direction
    public int PassengersCalculate(int route)
    {
        int vil1 = player.IsVillage(player.routes[route][player.routes[route].Count-1]);
        int vil2 = player.IsVillage(player.routes[route][0]);
        if (vil1 != vil2)
        {
            return Mathf.RoundToInt((((villages[vil1].Count*1f) / (villages[vil2].Count*1f)) * 5f)/(connections[vil1][vil2] * 1f));
        }
        else
        {
            return 0;
        }
    }
}
