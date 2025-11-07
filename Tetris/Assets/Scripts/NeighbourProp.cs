using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class NeighbourProp  {
    public List<Gem> gemms = new List<Gem>();
    public IEnumerable<Gem> GetGems
    {
        get { return gemms.Distinct(); }
    }
    public void AddGemms(Gem gem)
    {
        if (!gemms.Contains(gem)) gemms.Add(gem);
    }
}
