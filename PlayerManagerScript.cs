using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
public class PlayerManagerScript : MonoBehaviour//, IDragHandler
{
    public GameObject trainsui;
    public GameObject tracksui;
    public GameObject buildsui;
    public GameObject camera;
    public Vector2 startposition;
    public Vector2 difference;
    public bool dragged;
    public Tilemap details;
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
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousepos = Input.mousePosition; 
        Vector3Int tilepos = details.WorldToCell(mousepos);
        TileBase tile = details.GetTile(tilepos);
        if (Input.GetMouseButtonDown(1))
        {
            startposition = new Vector2 (mousepos.x,mousepos.y);
        }
        if (Input.GetMouseButton(1))
        {
            Vector2 currentposition = new Vector2 (mousepos.x,mousepos.y);
            difference = startposition - currentposition;
            startposition = currentposition;
            difference = new Vector2(difference.x/100,difference.y/100);
            Vector2 newposition = new Vector2 (camera.transform.position.x,camera.transform.position.y)+difference;
            Debug.Log(newposition);
            Debug.Log("penis"+difference);
            camera.transform.position = new Vector3(newposition.x,newposition.y,camera.transform.position.z);
        }
        if (Input.GetMouseButtonUp(1))
        {
            startposition = new Vector3(0,0,0);
        }
       
    }
    /*public void OnDrag (PointerEventData evda)
    {
        Debug.Log("Penis");
        position = new Vector2(camera.transform.position.x,camera.transform.position.y);
        position += evda.delta;
        camera.transform.position = new Vector3 (position.x,position.y,camera.transform.position.z);
    }*/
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
}
