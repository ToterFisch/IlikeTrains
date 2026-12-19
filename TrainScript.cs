using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Collections;
using TMPro;
public class TrainScript : MonoBehaviour
{
    public int pos;
    public float speed;
    public PlayerManagerScript player;
    public WorldManagerScript world;
    public Animator anna;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("PlayerManager").GetComponent<PlayerManagerScript>();
        world = GameObject.Find("WorldManager").GetComponent<WorldManagerScript>();
        anna = this.gameObject.GetComponent<Animator>();
        StartCoroutine(Chooo());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator Chooo()
    {
        player.routezustand[pos] = 2;
        for (int i = 0; i<player.routes[pos].Count; i++)
        {
            if (this.transform.position.x > player.details.GetCellCenterWorld(player.routes[pos][i]).x)
            {
                anna.SetInteger("direction",1);
            }
            else if (this.transform.position.x < player.details.GetCellCenterWorld(player.routes[pos][i]).x)
            {
                anna.SetInteger("direction",3);
            }
            else if (this.transform.position.y > player.details.GetCellCenterWorld(player.routes[pos][i]).y)
            {
                anna.SetInteger("direction",2);
            }
            else if (this.transform.position.y < player.details.GetCellCenterWorld(player.routes[pos][i]).y)
            {
                anna.SetInteger("direction",0);
            }
            while (this.transform.position == new Vector3(player.details.GetCellCenterWorld(player.routes[pos][i]).x, player.details.GetCellCenterWorld(player.routes[pos][i]).y, -6))
            {
                this.transform.position = Vector3.MoveTowards(transform.position,new Vector3(player.details.GetCellCenterWorld(player.routes[pos][i]).x, player.details.GetCellCenterWorld(player.routes[pos][i]).y, -6),Time.deltaTime*speed);
            }
        }
        player.routezustand[pos] = 3;
        yield return null;
    }
}
