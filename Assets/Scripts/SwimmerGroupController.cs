using UnityEngine;

public class SwimmerGroupController : MonoBehaviour
{
    [Header("Player detection")]
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider startArea;

    [Header("Swimmers")]
    [SerializeField] private SwimmerNpc[] swimmers;
    [SerializeField] private Transform[] linePositions;
    [SerializeField] private Transform[] startingBlocks;

    [Header("Timing")]
    [SerializeField] private float lineWaitTime = 3f;
    [SerializeField] private float positionTolerance = 0.2f;

    private bool raceStarted;
    private bool movingToLine;
    private bool movingToStartingBlocks;
    private float lineTimer;

    private void Awake()
    {
        if (startArea == null)
            startArea = GetComponent<BoxCollider>();

        if (startArea == null)
            Debug.LogError("Add a BoxCollider to the SwimmerGroupController object.", this);
    }

    private void Update()
    {
        if (!raceStarted && PlayerIsInsideStartArea())
            StartRace();

        if (!raceStarted)
            return;

        if (movingToLine)
        {
            if (AllSwimmersAtPositions(linePositions))
            {
                movingToLine = false;
                lineTimer = 0f;

                for (int i = 0; i < swimmers.Length; i++)
                {
                    swimmers[i].FaceTarget(startingBlocks[i]);
                    swimmers[i].SetLineIdle();
                }

                Debug.Log("All swimmers are in line.");
            }

            return;
        }

        if (!movingToStartingBlocks)
        {
            lineTimer += Time.deltaTime;

            if (lineTimer >= lineWaitTime)
            {
                movingToStartingBlocks = true;

                for (int i = 0; i < swimmers.Length; i++)
                    swimmers[i].MoveTo(startingBlocks[i]);

                Debug.Log("Swimmers moving to starting blocks.");
            }
        }
    }

    private void StartRace()
    {
        Debug.Log("RACE ACTIVATED: swimmers should start moving.", this);

        if (!ReferencesAreValid())
            return;

        for (int i = 0; i < swimmers.Length; i++)
            swimmers[i].MoveTo(linePositions[i]);

        raceStarted = true;
        movingToLine = true;

        Debug.Log("Race started. Swimmers moving into line.");
    }

    private bool PlayerIsInsideStartArea()
    {
        if (player == null || startArea == null)
            return false;

        Bounds bounds = startArea.bounds;
        Vector3 playerPosition = player.position;

        return playerPosition.x >= bounds.min.x &&
               playerPosition.x <= bounds.max.x &&
               playerPosition.z >= bounds.min.z &&
               playerPosition.z <= bounds.max.z;
    }

    private bool AllSwimmersAtPositions(Transform[] positions)
    {
        for (int i = 0; i < swimmers.Length; i++)
        {
            if (Vector3.Distance(
                    swimmers[i].transform.position,
                    positions[i].position) > positionTolerance)
            {
                return false;
            }
        }

        return true;
    }

    private bool ReferencesAreValid()
    {
        if (player == null ||
            startArea == null ||
            swimmers == null ||
            linePositions == null ||
            startingBlocks == null)
        {
            Debug.LogError("One or more race references are missing.", this);
            return false;
        }

        if (swimmers.Length == 0 ||
            swimmers.Length != linePositions.Length ||
            swimmers.Length != startingBlocks.Length)
        {
            Debug.LogError(
                "Swimmers, line positions, and starting blocks must have matching lengths.",
                this);

            return false;
        }

        for (int i = 0; i < swimmers.Length; i++)
        {
            if (swimmers[i] == null ||
                linePositions[i] == null ||
                startingBlocks[i] == null)
            {
                Debug.LogError("A swimmer position reference is missing.", this);
                return false;
            }
        }

        return true;
    }
}