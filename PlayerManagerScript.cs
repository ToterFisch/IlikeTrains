using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Collections;
using TMPro;
public class PlayerManagerScript : MonoBehaviour//, IDragHandler
{
    public Transform canvastransform;
    public GameObject negative;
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
    public Vector3Int lastroute;
    public int direction;
    public int dir;
    public TileBase[] straightstuff = new TileBase[4];
    public TileBase[] gaystuff = new TileBase[4];
    public Dictionary<Vector3Int,Track> tracks = new Dictionary<Vector3Int,Track>();
    
    public List<List<Vector3Int>> routes = new List<List<Vector3Int>>();
    //public List<bool> routesintact = new List<bool>();
    public List<int> routezustand = new List<int>();
    public int routecount;
    public int displayed;
    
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
        routecount  = -1;
        start = Vector3Int.zero;
        end = Vector3Int.zero;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Screen.width.ToString()+"and"+Screen.height.ToString());
        Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //the screen to world stuff solves a problem i had 
        Vector3Int tilepos = details.WorldToCell(mousepos);
        tilepos = new Vector3Int(tilepos.x,tilepos.y,-5);
        TileBase tile = details.GetTile(tilepos);
        TileBase routetile = routemap.GetTile(tilepos);
        int village = IsVillage(tilepos);
        //Debug.Log("village "+village);
        moneyui.text = money.ToString();
        if (village > -1)
        {
            Debug.Log("villaje"+village);
            ActivateVillage(village);
        }
        if (toplace == "route" && routetile == null && start != null && IsTrack(tilepos))
        {
            routemap.SetTile(lastroute,null);
            details.SetTile(last,null);
            routemap.SetTile(tilepos,FittingLine(tilepos));
            lastroute = tilepos;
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
                routemap.SetTile(lastroute,null);
                last = Vector3Int.zero;
                lastroute = Vector3Int.zero;
            }
            if (village == -1)
            {
                villageUI.SetActive(false);
            }
            
        }
        
        
        if (Input.GetMouseButtonDown(0))
        {
            
            if (toplace == "straight" && tile == straighttrackimage[direction] && CanPlaceTrack(tilepos))
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+2)%4,1,false));
                StartCoroutine(DoText(20,tilepos));
                
            }
            if (toplace == "gay" && tile == gaytrackimage[direction] && CanPlaceTrack(tilepos))
            {
                last = Vector3Int.zero;
                tracks.Add(tilepos,new Track(tilepos,direction,(direction+1)%4,1,false));
                StartCoroutine(DoText(20,tilepos));
            }
            if (toplace == "station" && tile == stationtiles[direction] && !IsTrack(tilepos))
            {
                if(village > -1)
                {
                    last = Vector3Int.zero;
                    tracks.Add(tilepos,new Track(tilepos,direction,(direction+2)%4,1,true));
                    StartCoroutine(DoText(50,tilepos));
                }
            }
            if (toplace == "route" &&  start == Vector3Int.zero && IsStation(tilepos) && routetile == FittingLine(tilepos))
            {
                Debug.Log("start");
                start = tilepos;
                routes[displayed].Add(tilepos);
                DisplayRoute(displayed);
                lastroute = Vector3Int.zero;
            }
            else if (toplace == "route" && start != Vector3Int.zero && IsTrack(tilepos) && !IsStation(tilepos) && CheckToConnect(tilepos) && routetile == FittingLine(tilepos))
            {
                
                routes[displayed].Add(tilepos);
                DisplayRoute(displayed);
                lastroute = Vector3Int.zero;
            }
            else if (toplace == "route" && start != Vector3Int.zero && end == Vector3Int.zero && IsStation(tilepos) && CheckToConnect(tilepos) && routetile == FittingLine(tilepos))
            {
                start = Vector3Int.zero;
                end = Vector3Int.zero;
                routes[displayed].Add(tilepos);
                world.SetConnection(displayed);
                HideRoutes();
                toplace = null;
                routezustand[displayed] = 1;
                displayed = -1;
                lastroute = Vector3Int.zero;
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
        Debug.Log("route: "+(routes.Count-1).ToString());
        foreach (Vector3Int marker in routes[rot])
        {
            Debug.Log("for: " + rot);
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
            //child.gameObject.GetComponent<RoutUIScript>().image = null;               the problem was i only destroyed the transform and not the object
            Destroy(child.gameObject);
        }
        for(int i= 0; i < routes.Count; i++)
        {
            GameObject newone = Instantiate(routeUI,routeContent.transform.position,routeContent.transform.rotation);
            newone.transform.SetParent(routeContent.transform);
            RoutUIScript script = newone.GetComponent<RoutUIScript>();
            script.pos = i;
        }
    }
    public IEnumerator DoText(int minus,Vector3Int pos)
    {
        money -= minus;
        GameObject obj = Instantiate (negative,details.GetCellCenterWorld(pos),Quaternion.Euler(0,0,0));
        obj.transform.SetParent(canvastransform);
        TMP_Text tex = obj.GetComponent<TMP_Text>();
        tex.text = "-"+minus.ToString();
        yield return new WaitForSeconds(2f);
        Destroy(obj);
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
    public bool CheckToConnect(Vector3Int pos)
    {
        Vector3Int[] directions =
        {
            new Vector3Int(pos.x,pos.y+1,pos.z),
            new Vector3Int(pos.x+1,pos.y,pos.z),
            new Vector3Int(pos.x,pos.y-1,pos.z),
            new Vector3Int(pos.x-1,pos.y,pos.z)
        };
        for (int i = 0; i<routes[displayed].Count; i++)
        {
            if (routes[displayed][i] == pos)
            {
                return false;
            }
        }
        if (routes[displayed].Contains(directions[tracks[pos].direction1]) || routes[displayed].Contains(directions[tracks[pos].direction2])){
            return true;
        }
        else {return false;}
    }
    public bool IsTrack(Vector3Int where)
    {
        foreach (Vector3Int key in tracks.Keys)
        {
            if (key == where)
            {
                return true;
            }
        }
        return false;
    }
    
    public bool IsStation (Vector3Int where)
    {
        if (IsTrack(where) && tracks[where].isStation)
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
        if (IsTrack(pos))
        {
            return false;
        }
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
    public void CashOut(int passengers, int route)
    {
        money += passengers * routes[route].Count;
    }
    public void NewRoute()
    {
        toplace = "route";
        List<Vector3Int> newone = new List<Vector3Int>();
        routecount ++;
        displayed = routecount;
        routes.Add(newone);
        routezustand.Add(0);
        Debug.Log(routecount);
        GameObject newui = Instantiate(routeUI,routeContent.transform.position,routeContent.transform.rotation);
        newui.transform.SetParent(routeContent.transform);
        RoutUIScript script = newui.GetComponent<RoutUIScript>();
        script.pos = routecount;
        script.chosen = true;
    }
}
