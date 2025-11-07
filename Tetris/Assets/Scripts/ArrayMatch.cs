using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class ArrayMatch : MonoBehaviour
{
    public readonly int SizeX=9;
    public readonly int SizeY=9;
    public Gem[,] gems;
    Gem GetGem1;
    Gem GetGem2;
    public Gem this[int r, int c]
    {
        get { return gems[r, c]; }
        set { gems[r, c] = value; }
    }
    void Start()
    {
    }
    void Update()
    {

    }
    public void OnSwapping(Gem gem1, Gem gem2)
    {
        GetGem1 = gem1;
        GetGem2 = gem2;

        HitGem hitGem = gem1.hitGem;
        gem1.OnInit(gem2.hitGem);
        gem2.OnInit(hitGem);
    }
    public void Lastsp()
    {
        OnSwapping(GetGem1, GetGem2);
    }
    void Awake()
    {
        gems = new Gem[SizeY, SizeX];
        for(int row = 0;row<SizeY;row++)
        {
            for (int c = 0; c < SizeX; c++)
            {
                gems[row, c] = new Gem(row, c);
            }
        }
    }
    public IEnumerable<Gem> GetNeighbours(IEnumerable<Gem> gemsIe)
    {
        List<Gem> gemslist = new List<Gem>();
        foreach(var g in gemsIe)
        {
            gemslist.AddRange(GetProp(g).GetGems);
        }
        return gemslist.Distinct();
    }
    public NeighbourProp GetProp(Gem gem)
    {
        NeighbourProp neighbour = new NeighbourProp();
        foreach(var g in MatchesHorrizontally(gem))
        {
            if (neighbour.gemms.Contains(g) == false) neighbour.gemms.Add(g);
        }
        foreach (var g in MatchesVertically(gem))
        {
            if (neighbour.gemms.Contains(g) == false) neighbour.gemms.Add(g);
        }
        return neighbour;
    }
    private IEnumerable<Gem> MatchesHorrizontally(Gem gem)
    {
        List<Gem> hormatch = new List<Gem>();
        hormatch.Add(gem);
        if (gem.x != 0)
        {
            for (int col = gem.x - 1; col >= 0; col--)
            {
                Gem l = gems[gem.y, col];
                if (l.match3(gem))
                {
                    hormatch.Add(l);
                }
                else
                {
                    break;
                }
            }
        }
        if (gem.x != SizeX - 1)
        {
            for (int col = gem.x + 1; col < SizeX; col++)
            {
                Gem r = gems[gem.y, col];
                if (r.match3(gem))
                {
                    hormatch.Add(r);
                }
                else
                {
                    break;
                }
            }
        }
        if (hormatch.Count() < 3)
        {
            hormatch.Clear();
        }
        return hormatch.Distinct();
    }
    public List<Gem> MatchesVer(Gem gem)
    {
        List<Gem> vermatch = new List<Gem> { gem };
        int d = gem.y - 1;
        int up = gem.y + 1;
        while (d>=0&&gems[d,gem.x].match3(gem))
        {
            vermatch.Add(gems[d, gem.x]);
            d--;
        }
        while (up < SizeY && gems[up, gem.x].match3(gem))
        {
            vermatch.Add(gems[up, gem.x]);
            up++;
        }
        return vermatch;
    }
    public List<Gem> MatchHoriz(Gem gem)
    {
        List<Gem> hormatch = new List<Gem> { gem };
        int l = gem.y - 1;
        int r = gem.y + 1;
        while (l >= 0 && gems[gem.y, l].match3(gem))
        {
            hormatch.Add(gems[gem.y, l]);
            l--;
        }
        while (r < SizeY && gems[gem.y, r].match3(gem))
        {
            hormatch.Add(gems[gem.y, r]);
            r++;
        }
        return hormatch;
    }
    private IEnumerable<Gem> MatchesVertically(Gem gem)
    {
        List<Gem> vermatch = new List<Gem>();
        
        vermatch.Add(gem);
        if (gem.y != 0)
        {
            for (int row = gem.y - 1; row >= 0; row--)
            {
                Gem down = gems[row, gem.x];
                if (down.match3(gem))
                {
                    vermatch.Add(down);
                }
                else
                {
                    break;
                }
            }
        }
        if (gem.y != SizeY - 1)
        {
            for (int row = gem.y + 1; row < SizeX; row++)
            {
                Gem up = gems[row, gem.x];
                if (up.match3(gem))
                {
                    vermatch.Add(up);
                }
                else
                {
                    break;
                }
            }
        }
        if(vermatch.Count()<3)
        {
            vermatch.Clear();
        }
        return vermatch.Distinct();
    }

    public UpdateAfterMatch UpdateAfter(IEnumerable<int> colum)
    {
        UpdateAfterMatch afterMatch = new UpdateAfterMatch();
        foreach (var c in colum)
        {
            for (int row = 0; row < SizeY-1; row++)
            {
                if (gems[row, c].hitGem==null)
                {
                    for (int row2 = row+1; row2 < SizeY; row2++)
                    {
                        if (!gems[row2, c].INull)
                        {
                            Gem gem1 = gems[row, c];
                            Gem gem2 = gems[row2, c];
                            gem1.OnInit(gem2.hitGem);
                            gem2.Nil();
                            afterMatch.MaxDistance = Mathf.Max(row2 - row, afterMatch.MaxDistance);
                            afterMatch.AddGemms(gem1);
                            break;
                        }
                    }
                }
            }
        }
        return afterMatch;
    }
    public bool GetBonusTypeWhite(string type,Gem gwhite)
    {
        string color = "white";
        if(gwhite.hitGem.type==color)
        {
            return true;
        }
        return false;
    }
    public IEnumerable<Gem> GetEmptyColumnsInfo(int column)
    {
        List<Gem> emptyMatches = new List<Gem>();
        for (int row = 0; row < SizeY; row++)
        {
            if (gems[row, column] == null) emptyMatches.Add(new Gem(row,column) { y = row, x = column });
        }
        return emptyMatches;
    }
    public IEnumerable<Gem> NullGemsonc(int collum)
    {
        List<Gem> gemsnull = new List<Gem>();
        for (int i = 0; i < SizeY; i++)
        {
            if(gems[i,collum].INull)
            {
                gemsnull.Add(gems[i, collum]);
            }
        }
        return gemsnull;
    }
}