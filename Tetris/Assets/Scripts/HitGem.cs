using UnityEngine;
using System.Collections;
public class HitGem : MonoBehaviour
{
    public string type;
    public Gem GetGem { get;set; }
    public void isGem(Gem g)
    {
        GetGem = g;
    }
    public bool isequal(HitGem hitgem)
    {
        return hitgem != null && hitgem.type == type;
    }

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}