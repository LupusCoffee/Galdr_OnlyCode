using UnityEngine;

public class TerrainManager : MonoBehaviour
{
    public static TerrainManager Instance;

    private Terrain closestTerrain, terrainLastFrame;
    private TerrainData _terrainData;
    private int alphamapWidth;
    private int alphamapHeight;

    private float[,,] _splatmapData;
    private int _numTextures;


    private void Awake()
    {
        if (Instance == null) Instance = this;
    }
    private void Update()
    {
        GetTerrainProps();
    }


    //Cache layer data, only when terrain changes
    private void GetTerrainProps()
    {
        if (closestTerrain == null)
        {
            if (Terrain.activeTerrain == null) return;
            closestTerrain = Terrain.activeTerrain;
        }
        if (terrainLastFrame == closestTerrain) return;

        _terrainData = closestTerrain.terrainData;
        alphamapWidth = _terrainData.alphamapWidth;
        alphamapHeight = _terrainData.alphamapHeight;

        _splatmapData = _terrainData.GetAlphamaps(0, 0, alphamapWidth, alphamapHeight);
        _numTextures = _splatmapData.Length / (alphamapWidth * alphamapHeight);

        terrainLastFrame = closestTerrain;
    }
    //Returns index of most prominent layer at position
    private int GetActiveTerrainTextureIdx(Vector3 pos)
    {
        Vector3 coordinate = ConvertToSplatMapCoordinate(pos);
        int strongestLayer = 0;
        float strongestWeight = 0f;

        for (int i = 0; i < _numTextures; i++)
        {
            float weight = _splatmapData[(int)coordinate.z, (int)coordinate.x, i];
            if (weight > strongestWeight)
            {
                strongestWeight = weight;
                strongestLayer = i;
            }
        }
        return strongestLayer;
    }
    private Vector3 ConvertToSplatMapCoordinate(Vector3 playerPos)
    {
        Vector3 coordinate = new Vector3();
        Terrain terrain = Terrain.activeTerrain;
        if (terrain.terrainData == null) return coordinate;

        Vector3 terrainPosition = terrain.transform.position;
        coordinate.x = ((playerPos.x - terrainPosition.x) / terrain.terrainData.size.x) * terrain.terrainData.alphamapWidth;
        coordinate.z = ((playerPos.z - terrainPosition.z) / terrain.terrainData.size.z) * terrain.terrainData.alphamapHeight;
        return coordinate;
    }


    public int GetTerrainAtPosition(Vector3 pos)
    {
        if (Terrain.activeTerrain == null) return 0;
        if (Terrain.activeTerrain.terrainData == null) return 0;

        return GetActiveTerrainTextureIdx(pos);
    }
    public TerrainData GetTerrainData() => _terrainData;
    public Terrain GetCurrentTerrain() => closestTerrain;
    public void SetCurrentTerrain(Terrain _terrain)
    {
        closestTerrain = _terrain;
        GetTerrainProps();
    }
}
