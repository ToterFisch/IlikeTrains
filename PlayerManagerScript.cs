using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;
public class PlayerManagerScript : MonoBehaviour//, IDragHandler
{
    public GameObject routeUI;
    public GameObject routeContent;
    public GameObject villageUI;
    public TMP_Text vilnameUI;
    public TMP_Text einwohnerUI;
    public WorldManagerScript world;
    public int money;
    public TMP_Text moneyui;
    public TileBase[] straighttrackimage = new TileBase[4];
    public TileBase[] gaytrackimage = new TileBase[4];
    public TileBase[] stationtiles = new TileBase[4];
    public GameObject trainsui;
    public GameObject tracksui;
    public GameObject buildsui;
    public GameObject camera;
    public Vector2 startposition;
    public Vector2 difference;
    public bool dragged;
    public Tilemap details;
    public Tilemap routemap;
    public string toplace;
    public Vector3Int last;
    public int direction;
    public int dir;
    public TileBase[] straightstuff = new TileBase[4];
    public TileBase[] gaystuff = new TileBase[4];
    public Dictionary<Vector3Int,Track> tracks = new Dictionary<Vector3Int,Track>();
    
    public List<List<Vector3Int>> routes = new List<List<Vector3Int>>();
    public int routecount;
    public int displayed;
    public int routecounter = -1;
    public Vector3Int start;
    public Vector3Int end;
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
        //Debug.Log("village "+village);
        moneyui.text = money.ToString();
        if (village > -1)
        {
            Debug.Log("villaje"+village);
            ActivateVillage(village);
        }
        if (toplace == "route" && start != null && IsTrack(tilepos))
        {
            details.SetTile(last,null);
            routemap.SetTile(tilepos,FittingLine(tilepos));
        }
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
                details.SetTile(tilepos,stationtiles[direction]);
                last = tilepos;
                
                
            }
            
            else
            {
                details.SetTile(last,null);
                last = Vector3Int.zero;
            }
            if (village == -1)
            {
                villageUI.SetActive(false);
            }
            
        }
        
        
        if (Input.GetMouseButtonDown(0))
        {
            if (toplace == "straight" && CanPlaceTrack(tilepos))
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+2)%4,1,false));
            }
            if (toplace == "gay" && CanPlaceTrack(tilepos))
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+1)%4,1,false));
            }
            if (toplace == "station")
            {
                if(village > -1)
                {
                    last = Vector3Int.zero;
                    tracks.Add(tilepos,new Track(tilepos,direction,(direction+2)%4,1,true));
                }
            }
        }
        if (Input.GetMouseButton(0))
        {
            if (toplace == "route" && start == null && IsStation(tilepos))
            {
                start = tilepos;
                routes[displayed].Add(tilepos);
                DisplayRoute(displayed);
            }
            else if (toplace == "route" && start != null && IsTrack(tilepos) && CheckToConnect(tilepos))
            {
                routes[displayed].Add(tilepos);
                DisplayRoute(displayed);
            }
            else if (toplace == "route" && start != null && end != null && IsStation(tilepos))
            {
                routes[displayed].Add(tilepos);
                DisplayRoutes(displayed);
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
            difference = new Vector2(difference.x*Time.deltaTime*10,difference.y*Time.deltaTime*10);
            Vector2 newposition = new Vector2 (camera.transform.position.x,camera.transform.position.y)+difference;
            camera.transform.position = new Vector3(newposition.x,newposition.y,camera.transform.position.z);
        }
        if (Input.GetMouseButtonUp(1))
        {
            startposition = new Vector3(0,0,0);
        }
        if(Input.GetAxisRaw("Mouse ScrollWheel") > 0)
        {
            dir = dir +1;
            dir = dir%4;
            direction = dir;
            
        }
        else if(Input.GetAxisRaw("Mouse ScrollWheel") < 0)
        {       
            if (direction > 0)
            {
                dir = dir -1;
                dir = dir%4;
            }
            else
            {
                dir = 3;
            }
            direction = dir;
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
    public void DisplayRoute(int rot)
    {
        routemap.ClearAllTiles();
        foreach (Vector3Int marker in routes[rot])
        {
            routemap.SetTile(marker,FittingLine(marker));
        }
        displayed = rot;
    }
    public void HideRoutes()
    {
        routemap.ClearAllTiles();
    }
    public void DisplayRouteUI()
    {
        foreach (Transform child in routeContent.transform)
        {
            Destroy(child);
        }
        for(int i= 0; i < routes.Count; i++)
        {
            GameObject newone = Instantiate(routeUI,routeContent.transform.position,routeContent.transform.rotation);
            newone.transform.SetParent(routeContent.transform);
            RoutUIScript script = newone.GetComponent<RoutUIScript>();
            script.pos = i;
        }
    }
    
    public TileBase FittingLine(Vector3Int where)
    {
        if (tracks[where].direction1 != (tracks[where].direction2 + 2) % 4)
        {
            return gaystuff[tracks[where].direction1];
        }
        else
        {
            return straightstuff[tracks[where].direction1];
        }
    }
    public bool CheckToConnect(Vector3Int where)
    {
        Vector3Int[] directions =
        {
            new Vector3Int(pos.x,pos.y+1,pos.z),
            new Vector3Int(pos.x+1,pos.y,pos.z),
            new Vector3Int(pos.x,pos.y-1,pos.z),
            new Vector3Int(pos.x-1,pos.y,pos.z)
        };
        tracks[where]
        if (toplace == "straight")
        {
            //Debug.Log("straigth");
            theoretical = new Track(pos,(direction+2)%4,direction,1,false);


            if (tracks.ContainsKey(directions[direction]))
            {
                Debug.Log(tracks[where].direction1.ToString()+tracks[where].direction2.ToString());    //these directions are the right ones
                if((tracks[directions[tracks[where].direction1]].direction1 == tracks[where].direction1 || tracks[directions[tracks[where].direction1]].direction2 == tracks[where].direction1) && routes[displayed].Contains(directions[tracks[where].direction1]))
                {
                    return true;
                }
            }
            if (tracks.ContainsKey(directions[(direction+2)%4]))
            {
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString()); //these directions are the right ones
                
                if(tracks[directions[(direction+2)%4]].direction1 == theoretical.direction2 || tracks[directions[(direction+2)%4]].direction2 == theoretical.direction2)
                {
                    return true;
                }
            }
        }
        else if (toplace == "gay")         //i forgot the "else" here
        {
            //Debug.Log("gay");
            theoretical = new Track(pos,(direction+2)%4,(direction+3)%4,1,false);

            if (tracks.ContainsKey(directions[direction]))
            {
                Debug.Log(direction);
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString());    //these directions are the right ones
                if(tracks[directions[direction]].direction1 == theoretical.direction1 || tracks[directions[direction]].direction2 == theoretical.direction1)
                {
                    return true;
                }
            }
            if (tracks.ContainsKey(directions[(direction+1)%4]))
            {
                Debug.Log((direction+1)%4);
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString()); //these directions are the right ones
                if(tracks[directions[(direction+1)%4]].direction1 == theoretical.direction2 || tracks[directions[(direction+1)%4]].direction2 == theoretical.direction2)
                {
                    return true;
                }
            }
        }
    }
    public bool IsTrack(Vector3Int where)
    {
        if (tracks[where] != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public bool IsStation (Vector3Int where)
    {
        if (tracks[where].isStation)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public int IsVillage(Vector3Int pos)
    {
        
        //Debug.Log("looking for Village");                         This first bit works but after that it doesnt or does it
        for (int i = 0; i < world.villages.Count; i++)
        {
            //Debug.Log(world.villages[0][1]+"in"+pos);
            //Debug.Log(world.villages[i][1]==pos);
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

        for (int i = 0; i < 4; i++) //4 and not 3 (made a stupid mistake)
        {
            for (int o = 0; o < world.villages.Count; o++)
            {
                //Debug.Log(world.villages[0][1]+"in"+directions[i]);
                //Debug.Log(world.villages[0][2]==directions[i]);
                if (world.villages[o].Contains(directions[i]))
                {
                    return o;
                }
            }
        }
        return -1;
    }
    public bool CanPlaceTrack(Vector3Int pos)
    {
        Vector3Int[] directions =
        {
            new Vector3Int(pos.x,pos.y+1,pos.z),
            new Vector3Int(pos.x+1,pos.y,pos.z),
            new Vector3Int(pos.x,pos.y-1,pos.z),
            new Vector3Int(pos.x-1,pos.y,pos.z)
            
            
        };
        Track theoretical = new Track(pos,-1,-1,-1,false);
        if (toplace == "straight")
        {
            //Debug.Log("straigth");
            theoretical = new Track(pos,(direction+2)%4,direction,1,false);


            if (tracks.ContainsKey(directions[direction]))
            {
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString());    //these directions are the right ones
                if(tracks[directions[direction]].direction1 == theoretical.direction1 || tracks[directions[direction]].direction2 == theoretical.direction1)
                {
                    return true;
                }
            }
            if (tracks.ContainsKey(directions[(direction+2)%4]))
            {
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString()); //these directions are the right ones
                
                if(tracks[directions[(direction+2)%4]].direction1 == theoretical.direction2 || tracks[directions[(direction+2)%4]].direction2 == theoretical.direction2)
                {
                    return true;
                }
            }
        }
        else if (toplace == "gay")         //i forgot the "else" here
        {
            //Debug.Log("gay");
            theoretical = new Track(pos,(direction+2)%4,(direction+3)%4,1,false);

            if (tracks.ContainsKey(directions[direction]))
            {
                Debug.Log(direction);
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString());    //these directions are the right ones
                if(tracks[directions[direction]].direction1 == theoretical.direction1 || tracks[directions[direction]].direction2 == theoretical.direction1)
                {
                    return true;
                }
            }
            if (tracks.ContainsKey(directions[(direction+1)%4]))
            {
                Debug.Log((direction+1)%4);
                Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString()); //these directions are the right ones
                if(tracks[directions[(direction+1)%4]].direction1 == theoretical.direction2 || tracks[directions[(direction+1)%4]].direction2 == theoretical.direction2)
                {
                    return true;
                }
            }
        }
        
    
        //Debug.Log(theoretical.direction1);
        /*for (int i = 0; i<4; i++)
        {
            Debug.Log(directions[i]);
            if (tracks.ContainsKey(directions[i]))
            {
                Debug.Log(tracks[directions[i]].direction1.ToString()+tracks[directions[i]].direction2.ToString()+theoretical.direction2.ToString()+theoretical.direction1.ToString());
                Debug.Log((tracks[directions[i]].direction1 == theoretical.direction1).ToString() + (tracks[directions[i]].direction1 == theoretical.direction2).ToString() + (tracks[directions[i]].direction2 == theoretical.direction1).ToString() + (tracks[directions[i]].direction2 == theoretical.direction2).ToString());
                if (tracks[directions[i]].direction1 == theoretical.direction1 || tracks[directions[i]].direction1 == theoretical.direction2 || tracks[directions[i]].direction2 == theoretical.direction1 || tracks[directions[i]].direction2 == theoretical.direction2)
                {
                    return true;
                }
            }
            
        }*/
        /*if (tracks.ContainsKey(directions[theoretical.direction1]))
        {
            Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString());    //these directions are the right ones
            if(tracks[directions[theoretical.direction1]].direction1 == theoretical.direction1 || tracks[directions[theoretical.direction1]].direction2 == theoretical.direction1)
            {
                return true;
            }
        }
        if (tracks.ContainsKey(directions[theoretical.direction2]))
        {
            Debug.Log(theoretical.direction1.ToString()+theoretical.direction2.ToString()); //these directions are the right ones
            if(tracks[directions[theoretical.direction2]].direction1 == theoretical.direction2 || tracks[directions[theoretical.direction2]].direction2 == theoretical.direction2)
            {
                return true;
            }
        }*/
        return false;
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
        Debug.Log("trainsopen");
        trainsui.SetActive(true);
        tracksui.SetActive(false);
        buildsui.SetActive(false);
        DisplayRouteUI();
    }
    public void OpenTracks()
    {
        Debug.Log("tracksopen");
        trainsui.SetActive(false);
        tracksui.SetActive(true);
        buildsui.SetActive(false);
    }
    public void OpenBuilds()
    {
        Debug.Log("buildsopen");
        trainsui.SetActive(false);
        tracksui.SetActive(false);
        buildsui.SetActive(true);
    }
    public void setToPlace(string text)
    {
        toplace = text;
    }
    public void NewRoute()
    {
        toplace = "route";
        List<Vector3Int> newone = new List<Vector3Int>();
        routecount ++;
        displayed = routecount;
        routes.Add(newone);
        
        GameObject newui = Instantiate(routeUI,routeContent.transform.position,routeContent.transform.rotation);
        newui.transform.SetParent(routeContent.transform);
        RoutUIScript script = newui.GetComponent<RoutUIScript>();
        script.pos = routecount;
        script.chosen = true;
    }
}
