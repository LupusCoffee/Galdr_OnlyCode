using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Audio_PlayerFootstepsController : MonoBehaviour
{
    FootstepGround currentGround;
    TerrainLayer currentTerrainLayer;
    
    [SerializeField] private SO_FootstepAudioData footstepAudioData;

    [SerializeField] private float groundedLength = 0.5f;
    [SerializeField] private float initialDelay;
    
    [SerializeField] private float currentFootstepSfxFrequency;
    [SerializeField] private float playerFootstepsSfxFrequency;
    [SerializeField] private float thornshellFootstepSfxFrequency;
    [SerializeField] private float devourerFootstepSfxFrequency;
    
    IEnumerator currentContinousFootsteps;

    bool onTerrain = true;
    bool isGrounded = true; //probably needed for falling

    FootstepEvents currentSteps;


    //Event Subscription
    private void OnEnable()
    {
        UserInputs.Instance._playerMove.performed += StartFootsteps;
        UserInputs.Instance._playerMove.canceled += EndFootsteps;

        //if already moving when enabled
        if (UserInputs.Instance._playerMove.IsPressed()) StartFootsteps(default);
    }
    private void OnDisable()
    {
        UserInputs.Instance._playerMove.performed -= StartFootsteps;
        UserInputs.Instance._playerMove.canceled -= EndFootsteps;
    }

    
    //Awake lol
    private void Awake()
    {
        if (!gameObject.CompareTag("Feet")) enabled = false;
    }


    //Set Footstep Type
    private void Update()
    {
        SetGroundFromTags();
        if (onTerrain) SetGroundFromTerrainLayer();

        SetSteps();
    }
    private void SetGroundFromTags()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundedLength))
        {
            isGrounded = false;
            return;
        }

        isGrounded = true;

        GameObject ground = hit.collider.gameObject;
        onTerrain = ground.CompareTag("Terrain");

        if (ground.CompareTag("Grass")) currentGround = FootstepGround.GRASS;
        else if (ground.CompareTag("Gravel")) currentGround = FootstepGround.GRAVEL;
        else if (ground.CompareTag("Stone")) currentGround = FootstepGround.STONE;
    }
    private void SetGroundFromTerrainLayer()
    {
        if (footstepAudioData == null) return;

        TerrainManager terrainManager = TerrainManager.Instance;
        int terrainLayerIdx = terrainManager.GetTerrainAtPosition(transform.position);
        if (terrainManager.GetTerrainData() == null) return;

        currentTerrainLayer = terrainManager.GetTerrainData().terrainLayers[terrainLayerIdx];

        currentGround = footstepAudioData.GetGround(currentTerrainLayer);
    }
    private void SetSteps()
    {
        if (footstepAudioData == null) return;

        if (Player.Instance.isOutOfBody)
        {
            Player.PlayerBody body = Player.Instance.GetCurrentBody();
            currentSteps = footstepAudioData.GetCreatureEvents(body);

            if (body == Player.PlayerBody.Thornshell) currentFootstepSfxFrequency = thornshellFootstepSfxFrequency;
            else currentFootstepSfxFrequency = devourerFootstepSfxFrequency;
            return;
        }

        currentSteps = footstepAudioData.GetGroundEvents(currentGround);
        currentFootstepSfxFrequency = playerFootstepsSfxFrequency;
    }


    //Play Start, Continuous, End Footsteps
    private void StartFootsteps(InputAction.CallbackContext context)
    {
        if (currentContinousFootsteps != null) return;

        currentContinousFootsteps = StartFootstepsCoroutine();

        StartCoroutine(currentContinousFootsteps);
    }
    private IEnumerator StartFootstepsCoroutine()
    {
        yield return new WaitForSeconds(initialDelay);

        PostStep(currentSteps.startStep);

        while (true)
        {
            yield return new WaitForSeconds(currentFootstepSfxFrequency);

            PostStep(currentSteps.continousStep);
        }
    }
    private void EndFootsteps(InputAction.CallbackContext context)
    {
        if (currentContinousFootsteps != null) StopCoroutine(currentContinousFootsteps);
        currentContinousFootsteps = null;

        PostStep(currentSteps.endStep);
    }
    private void PostStep(AK.Wwise.Event stepEvent)
    {
        if (!isGrounded || stepEvent == null || !stepEvent.IsValid()) return;

        SfxManager.Instance.PostEvent(stepEvent, gameObject);
    }
}
