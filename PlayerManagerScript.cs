using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;
public class PlayerManagerScript : MonoBehaviour//, IDragHandler
{
    public GameObject villageUI;
    public TMP_Text vilnameUI;
    public TMP_Text einwohnerUI;
    public WorldManagerScript world;
    public int money;
    public TMP_Text moneyui;
    public TileBase[] straighttrackimage = new TileBase[4];
    public TileBase[] gaytrackimage = new TileBase[4];
    public TileBase stationtile;
    public GameObject trainsui;
    public GameObject tracksui;
    public GameObject buildsui;
    public GameObject camera;
    public Vector2 startposition;
    public Vector2 difference;
    public bool dragged;
    public Tilemap details;
    public string toplace;
    public Vector3Int last;
    public int direction;
    public Dictionary<Vector3Int,Track> tracks = new Dictionary<Vector3Int,Track>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GameObject.Find("Main Camera");
        dragged = false;
        trainsui = GameObject.Find("Trainpanel");
        tracksui = GameObject.Find("Trackpanel");
        buildsui = GameObject.Find("Buildingpanel");
        tracksui.SetActive(false);
        buildsui.SetActive(false);
        direction = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //the screen to world stuff solves a problem i had 
        Vector3Int tilepos = details.WorldToCell(mousepos);
        tilepos = new Vector3Int(tilepos.x,tilepos.y,-5);
        TileBase tile = details.GetTile(tilepos);
        int village = IsVillage(tilepos);
        Debug.Log("village "+village);
        moneyui.text = money.ToString();
        if (tile == null || tilepos == last)
        {
            if (toplace == "straight")
            {
                details.SetTile(last,null);
                details.SetTile(tilepos,straighttrackimage[direction]);
                last = tilepos;
            }
            else if (toplace == "gay")
            {
                details.SetTile(last,null);
                details.SetTile(tilepos,gaytrackimage[direction]);
                last = tilepos;
            }
            else if (toplace == "station")
            {
                
                details.SetTile(last,null);
                details.SetTile(tilepos,gaytrackimage[direction]);
                last = tilepos;
            }
            
            else
            {
                details.SetTile(last,null);
                last = Vector3Int.zero;
            }
            villageUI.SetActive(false);
        }
        else if (village > -1)
        {
            ActivateVillage(village);
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            if (toplace == "straight")
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+2)%4,1));
            }
            if (toplace == "gay")
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+1)%4,1));
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            startposition = new Vector2 (mousepos.x,mousepos.y);
        }
        if (Input.GetMouseButton(1))
        {
            Vector2 currentposition = new Vector2 (mousepos.x,mousepos.y);
            difference = startposition - currentposition;
            startposition = currentposition;
            difference = new Vector2(difference.x*Time.deltaTime*500,difference.y*Time.deltaTime*500);
            Vector2 newposition = new Vector2 (camera.transform.position.x,camera.transform.position.y)+difference;
            camera.transform.position = new Vector3(newposition.x,newposition.y,camera.transform.position.z);
        }
        if (Input.GetMouseButtonUp(1))
        {
            startposition = new Vector3(0,0,0);
        }
        if(Input.GetAxisRaw("Mouse ScrollWheel") > 0)
        {
            direction = direction +1;
            direction = direction%4;
        }
        else if(Input.GetAxisRaw("Mouse ScrollWheel") < 0)
        {       
            direction = direction -1;
            direction = Mathf.Abs(direction%4);
        }
        if (Input.GetKey(KeyCode.Escape))
        {
            if (toplace != null)
            {
                toplace = null;
                details.SetTile(last,null);
                last = Vector3Int.zero;
            }
        }
    }
    /*public void OnDrag (PointerEventData evda)
    {
        Debug.Log("Penis");
        position = new Vector2(camera.transform.position.x,camera.transform.position.y);
        position += evda.delta;
        camera.transform.position = new Vector3 (position.x,position.y,camera.transform.position.z);
    }*/
    public void ActivateVillage(int i)
    {
        villageUI.SetActive(true);
        einwohnerUI.text = world.villages[i].Count.ToString()+"00";
        vilnameUI.text = (world.villagename[i]);
    }
    public int IsVillage(Vector3Int pos)
    {
        
        Debug.Log("looking for Village");
        for (int i = 0; i < world.villages.Count; i++)
        {
            Debug.Log(world.villages[0][1]+"in"+pos);
            Debug.Log(world.villages[i][1]==pos);
            if (world.villages[i].Contains(pos))
            {
                return i;
            }
        }
        //Debug.Log("after For");
        Vector3Int[] directions =
        {
            new Vector3Int(pos.x-1,pos.y,pos.z),
            new Vector3Int(pos.x+1,pos.y,pos.z),
            new Vector3Int(pos.x,pos.y-1,pos.z),
            new Vector3Int(pos.x,pos.y+1,pos.z)
        };
        /*TileBase[] directiontiles = {
            details.GetTile(directions[0]),
            details.GetTile(directions[1]),
            details.GetTile(directions[2]),                         dont know why i did this it is completely unecessary
            details.GetTile(directions[3])
        };*/

        for (int i = 0; i < 3; i++)
        {
            for (int o = 0; o < world.villages.Count; o++)
            {
                if (world.villages[o].Contains(directions[i]))
                {
                    return o;
                }
            }
        }
        return -1;
    }
    public int IsForest(Vector3Int pos)
    {
        for (int i = 0; i < world.forests.Count; i++)
        {
            if (world.villages[i].Contains(pos))
            {
                return i;
            }
        }
        return 0;
    }
    public void OpenTrains()
    {
        trainsui.SetActive(true);
        tracksui.SetActive(false);
        buildsui.SetActive(false);
    }
    public void OpenTracks()
    {
        trainsui.SetActive(false);
        tracksui.SetActive(true);
        buildsui.SetActive(false);
    }
    public void OpenBuilds()
    {
        trainsui.SetActive(false);
        tracksui.SetActive(false);
        buildsui.SetActive(true);
    }
    public void setToPlace(string text)
    {
        toplace = text;
    }
}
