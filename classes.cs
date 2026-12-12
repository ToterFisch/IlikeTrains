using UnityEngine;

public class Track
{
    public Vector3Int position;
    public int direction1;
    public int direction2;
    public bool isStation;
    public int quality; //quality 10 means its a train station the other ones are used to calculate the speed
    //public int direction3; as soon as you can place normal tracks
    public Track(Vector3Int position, int direction1, int direction2, int quality, bool isStation)
    {
        this.position = position;
        this.direction1 = direction1;
        this.direction2 = direction2;
        this.quality = quality;
        this.isStation = isStation;
    } 
}
