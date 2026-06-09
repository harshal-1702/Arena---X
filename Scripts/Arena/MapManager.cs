using UnityEngine;

public class MapManager : MonoBehaviour
{
    public enum MapType
    {
        IronArena,
        TrackZone,
        SkyGrid,
        LavaFortress,
        FrostBase
    }

    public MapType currentMap;

    public GameObject ironArena;
    public GameObject trackZone;
    public GameObject skyGrid;
    public GameObject lavaMap;
    public GameObject frostMap;

    void Start()
    {
        LoadMap(currentMap);
    }

    public void LoadMap(MapType map)
    {
        ironArena.SetActive(false);
        trackZone.SetActive(false);
        skyGrid.SetActive(false);
        lavaMap.SetActive(false);
        frostMap.SetActive(false);

        switch (map)
        {
            case MapType.IronArena:
                ironArena.SetActive(true);
                break;
            case MapType.TrackZone:
                trackZone.SetActive(true);
                break;
            case MapType.SkyGrid:
                skyGrid.SetActive(true);
                break;
            case MapType.LavaFortress:
                lavaMap.SetActive(true);
                break;
            case MapType.FrostBase:
                frostMap.SetActive(true);
                break;
        }
    }
}
