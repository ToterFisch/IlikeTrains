using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class PlayerManagerScript : MonoBehaviour//, IDragHandler
{
    public GameObject camera;
    public Vector2 startposition;
    public Vector2 difference;
    public bool dragged;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GameObject.Find("Main Camera");
        dragged = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startposition = new Vector2 (Input.mousePosition.x,Input.mousePosition.y);
        }
        if (Input.GetMouseButton(0))
        {
            Vector2 currentposition = new Vector2 (Input.mousePosition.x,Input.mousePosition.y);
            difference = startposition - currentposition;
            startposition = currentposition;
            difference = new Vector2(difference.x/100,difference.y/100);
            Vector2 newposition = new Vector2 (camera.transform.position.x,camera.transform.position.y)+difference;
            Debug.Log(newposition);
            Debug.Log("penis"+difference);
            camera.transform.position = new Vector3(newposition.x,newposition.y,camera.transform.position.z);
        }
        if (Input.GetMouseButtonUp(0))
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
}
