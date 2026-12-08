using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class PlayerManagerScript : MonoBehaviour, IDragHandler
{
    public GameObject camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GameObject.Find("MainCamera");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnDrag (PointerEventData evda)
    {
        camera.transform.position += evda.transform.position;
    }
}
