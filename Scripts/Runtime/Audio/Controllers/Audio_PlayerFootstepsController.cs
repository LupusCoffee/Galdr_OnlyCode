using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Audio_PlayerFootstepsController : MonoBehaviour
{
    FootstepGround currentGround;
    TerrainLayer currentTerrainLayer;
    
    [SerializeField] private SO_FootstepGrounds footstepGrounds;

    [SerializeField] private float groundedLength = 0.5f;
    [SerializeField] private float initialDelay;
    [SerializeField] private float currentFootstepSfxFrequency;
    [SerializeField] private float playerFootstepsSfxFrequency;
    [SerializeField] private float thornshellFootstepSfxFrequency;
    [SerializeField] private float devourerFootstepSfxFrequency;
    IEnumerator currentContinousFootsteps;

    bool onTerrain = true;
    bool isGrounded = true; //probably needed for falling

    string startStep;
    string continousStep;
    string endStep;


    //Event Subscription
    private void OnEnable()
    {
        UserInputs.Instance._playerMove.performed += StartFootsteps;
        UserInputs.Instance._playerMove.canceled += EndFootsteps;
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
        if (footstepGrounds == null) return;

        TerrainManager terrainManager = TerrainManager.Instance;
        if (terrainManager.GetCurrentTerrain() == null || terrainManager.GetTerrainData() == null) return;

        int terrainLayerIdx = terrainManager.GetTerrainAtPosition(transform.position);
        currentTerrainLayer = terrainManager.GetTerrainData().terrainLayers[terrainLayerIdx];

        currentGround = footstepGrounds.GetGround(currentTerrainLayer);
    }
    
    private void SetSteps()
    {
        if (Player.Instance.isOutOfBody)
        {
            if (Player.Instance.GetCurrentBody() == Player.PlayerBody.Thornshell)
            {
                startStep = "Play_ThornshellMovement";
                continousStep = "Play_ThornshellMovement";
                endStep = "Stop_ThornshellMovement2";
                currentFootstepSfxFrequency = thornshellFootstepSfxFrequency;
            }
            else
            {
                startStep = "";
                continousStep = "";
                endStep = "";
                currentFootstepSfxFrequency = devourerFootstepSfxFrequency;
            }

            return;
        }

        currentFootstepSfxFrequency = playerFootstepsSfxFrequency;

        switch (currentGround)
        {
            case FootstepGround.GRASS:
                startStep = "Player_FootstepsStartGrass_Play";
                continousStep = "Player_FootstepsContinousGrass_Play";
                endStep = "Player_FootstepsEndGrass_Play";
                break;

            case FootstepGround.GRAVEL:
                startStep = "Player_FootstepsStartGravel_Play";
                continousStep = "Player_FootstepsContinousGravel_Play";
                endStep = "Player_FootstepsEndGravel_Play";
                break;

            case FootstepGround.STONE:
                startStep = "Player_FootstepsStartStone_Play";
                continousStep = "Player_FootstepsContinousStone_Play";
                endStep = "Player_FootstepsEndStone_Play";
                break;
        }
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

        if (isGrounded) SfxManager.Instance.PostEvent(startStep, gameObject);

        while (true)
        {
            yield return new WaitForSeconds(currentFootstepSfxFrequency);

            if (isGrounded) SfxManager.Instance.PostEvent(continousStep, gameObject);
        }
    }
    private void EndFootsteps(InputAction.CallbackContext context)
    {
        if (currentContinousFootsteps != null) StopCoroutine(currentContinousFootsteps);
        currentContinousFootsteps = null;

        if (isGrounded) SfxManager.Instance.PostEvent(endStep, gameObject);
    }
}
