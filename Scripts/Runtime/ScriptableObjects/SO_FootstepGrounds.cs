using System;
using System.Collections.Generic;
using UnityEngine;

public enum FootstepGround { GRASS, GRAVEL, STONE }

//Maps each painted terrain layer to the footstep ground it should sound like
[CreateAssetMenu(fileName = "SO_FootstepGrounds", menuName = "Scriptable Objects/Audio/Footstep Grounds")]
public class SO_FootstepGrounds : ScriptableObject
{
    [Serializable]
    private struct TerrainLayerGround
    {
        public TerrainLayer terrainLayer;
        public FootstepGround ground;
    }

    [SerializeField] private List<TerrainLayerGround> terrainLayerGrounds = new List<TerrainLayerGround>();
    [SerializeField] private FootstepGround defaultGround = FootstepGround.GRAVEL;

    
    private Dictionary<TerrainLayer, FootstepGround> groundByTerrainLayer;


    private void OnEnable() => groundByTerrainLayer = null;
    private void OnValidate() => groundByTerrainLayer = null;


    public FootstepGround GetGround(TerrainLayer terrainLayer)
    {
        if (groundByTerrainLayer == null) BuildLookup();

        if (terrainLayer != null && groundByTerrainLayer.TryGetValue(terrainLayer, out FootstepGround ground)) return ground;

        return defaultGround;
    }

    private void BuildLookup()
    {
        groundByTerrainLayer = new Dictionary<TerrainLayer, FootstepGround>();

        foreach (TerrainLayerGround terrainLayerGround in terrainLayerGrounds)
        {
            if (terrainLayerGround.terrainLayer != null)
            {
                groundByTerrainLayer[terrainLayerGround.terrainLayer] = terrainLayerGround.ground;
            }   
        }
    }
}
