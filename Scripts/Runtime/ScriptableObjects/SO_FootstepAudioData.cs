using System;
using System.Collections.Generic;
using UnityEngine;

public enum FootstepGround { GRASS, GRAVEL, STONE }

[Serializable]
public struct FootstepEvents
{
    public AK.Wwise.Event startStep;
    public AK.Wwise.Event continousStep;
    public AK.Wwise.Event endStep;
}

[CreateAssetMenu(fileName = "SO_FootstepAudioData", menuName = "Scriptable Objects/Audio/Footstep Audio Data")]
public class SO_FootstepAudioData : ScriptableObject
{
    [Serializable]
    private struct TerrainLayerGround
    {
        public TerrainLayer terrainLayer;
        public FootstepGround ground;
    }

    [SerializeField] private List<TerrainLayerGround> terrainLayerGrounds = new List<TerrainLayerGround>();
    [SerializeField] private FootstepGround defaultGround = FootstepGround.GRAVEL;

    [SerializeField] private FootstepEvents grassEvents;
    [SerializeField] private FootstepEvents gravelEvents;
    [SerializeField] private FootstepEvents stoneEvents;
    [SerializeField] private FootstepEvents thornshellEvents;


    private Dictionary<TerrainLayer, FootstepGround> groundByTerrainLayer;


    private void OnEnable()
    {
        groundByTerrainLayer = null;
    }

    private void OnValidate()
    {
        groundByTerrainLayer = null;
    }

    private void Init()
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
    
    public FootstepGround GetGround(TerrainLayer terrainLayer)
    {
        if (groundByTerrainLayer == null) Init();

        if (terrainLayer != null && groundByTerrainLayer.TryGetValue(terrainLayer, out FootstepGround ground)) return ground;

        return defaultGround;
    }

    public FootstepEvents GetGroundEvents(FootstepGround ground)
    {
        switch (ground)
        {
            case FootstepGround.GRASS: return grassEvents;
            case FootstepGround.STONE: return stoneEvents;
            default: return gravelEvents;
        }
    }

    public FootstepEvents GetCreatureEvents(Player.PlayerBody body)
    {
        switch (body)
        {
            case Player.PlayerBody.Thornshell: return thornshellEvents;
            default: return new FootstepEvents(); //no footsteps for this body
        }
    }
}
