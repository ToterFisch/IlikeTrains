using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;
public class RoutUIScript : MonoBehaviour, IPointerDownHandler
{
    public int pos;
    public TMP_Text display;
    public PlayerManagerScript player;
    public bool chosen;
    public Image image;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("PlayerManager").GetComponent<PlayerManagerScript>();
        image = this.gameObject.GetComponent<Image>();
        chosen = false;
    }

    // Update is called once per frame
    void Update()
    {
        display.text = "Route "+pos.ToString();
        if (player.displayed != pos && chosen == true)
        {
            
            chosen = false;
            player.HideRoutes();
            player.toplace = null;
            image.color = new Color(255, 255, 255 );
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        
        if (chosen)
        {
            player.HideRoutes();
            player.toplace = null;
            player.displayed = -1;
            image.color = new Color(255, 255, 255 );
            chosen = false;
        }
        else if (player.routezustand[pos] == 0)
        {
            player.DisplayRoute(pos);
            player.toplace = "route";
            image.color = new Color(0, 0, 0 );
            chosen = true;
        }
        else if (player.routezustand[pos] > 0)
        {
            player.DisplayRoute(pos);
            image.color = new Color(0,0,0);
            chosen = true;
        }
        //Debug.Log("clicked");
    }
}
