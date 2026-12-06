using System.Collections;
using UnityEngine;

public class SwimmerGroupController : MonoBehaviour
{
    [Header("Swimmers")]
    [SerializeField] private SwimmerNpc[] swimmers;
    [SerializeField] private Transform[] linePositions;
    [SerializeField] private Transform[] startingBlocks;
    [SerializeField] private Transform[] endBlocks;
    [Header("Timing")]
    [SerializeField] private float lineWaitTime = 3f;
    [SerializeField] private float positionTolerance = 0.2f;

    [Header("Second official announcement")]
    [SerializeField] private AudioSource secondOfficialAudioSource;
    [SerializeField] private AudioClip heatEightAudioClip;
    [SerializeField] private AudioSource heatAudioSource;
    [SerializeField] private AudioClip heatAudioClip;
    [SerializeField] private AudioSource ambientAudioSource;
    [SerializeField] private AudioClip startingBlockAudioClip;
    [Header("Simulation end")]
    [SerializeField] private GameObject simulationOverMessage;
    [SerializeField] private AudioSource simulationOverAudioSource;
    [SerializeField] private AudioClip simulationOverAudioClip;

    private bool raceStarted;
    private bool movingToLine;
    private bool movingToStartingBlocks;
    private float lineTimer;
    private bool heatAnnouncementPlayed;
    private bool lineAnnouncementPlaying;
    private bool startAnnouncementPlaying;
    private bool blockAnnouncementPlaying;
    private bool startingBlockAnnouncementPlaying;
    private bool simulationEnded;

    private void Awake()
    {
        if (simulationOverMessage != null)
            simulationOverMessage.SetActive(false);
    }

    public void StartRace()
    {
        if (raceStarted || startAnnouncementPlaying)
            return;

        if (!ReferencesAreValid())
            return;

        StartCoroutine(StartRaceAfterAnnouncement());
    }

    private IEnumerator StartRaceAfterAnnouncement()
    {
        startAnnouncementPlaying = true;

        if (secondOfficialAudioSource != null &&
            heatEightAudioClip != null)
        {
            secondOfficialAudioSource.PlayOneShot(heatEightAudioClip);

            yield return new WaitForSeconds(
                heatEightAudioClip.length);
        }

        for (int i = 0; i < swimmers.Length; i++)
            swimmers[i].MoveTo(linePositions[i]);

        raceStarted = true;
        movingToLine = true;
        startAnnouncementPlaying = false;

        Debug.Log(
            "Official announcement finished. Swimmers moving into line.",
            this);
    }

    private void Update()
    {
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

                Debug.Log("All swimmers are in line.", this);
            }

            return;
        }

        if (lineAnnouncementPlaying)
            return;

        if (!movingToStartingBlocks &&
            !startingBlockAnnouncementPlaying)
        {
            lineTimer += Time.deltaTime;

            if (lineTimer >= lineWaitTime)
                StartCoroutine(PlayStartingBlockAnnouncement());
        }

        if (movingToStartingBlocks &&
            !simulationEnded &&
            AllSwimmersAtPositions(startingBlocks))
        {
            EndSimulation();
        }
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
        if (swimmers == null ||
            linePositions == null ||
            startingBlocks == null)
        {
            Debug.LogError("Race references are missing.", this);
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

    private IEnumerator PlayHeatAnnouncement()
    {
        if (secondOfficialAudioSource != null &&
            heatEightAudioClip != null)
        {
            secondOfficialAudioSource.PlayOneShot(heatEightAudioClip);

            yield return new WaitForSeconds(
                heatEightAudioClip.length);
        }

        if (heatAudioSource != null && heatAudioClip != null)
            heatAudioSource.PlayOneShot(heatAudioClip);

        if (ambientAudioSource != null)
            ambientAudioSource.Play();

        StartCoroutine(FadeInHeatThenAmbient());

        for (int i = 0; i < swimmers.Length; i++)
        {
            swimmers[i].FaceTarget(startingBlocks[i]);
            swimmers[i].SetLineIdle();
        }

        lineTimer = 0f;
        lineAnnouncementPlaying = false;

        Debug.Log("Heat announcement finished. Line idle animation started.", this);
    }

    private IEnumerator AnnounceHeatThenMoveToBlocks()
    {
        blockAnnouncementPlaying = true;

        if (secondOfficialAudioSource != null &&
            heatEightAudioClip != null)
        {
            secondOfficialAudioSource.PlayOneShot(heatEightAudioClip);

            yield return new WaitForSeconds(
                heatEightAudioClip.length);
        }

        movingToStartingBlocks = true;

        for (int i = 0; i < swimmers.Length; i++)
            swimmers[i].MoveTo(startingBlocks[i]);

        blockAnnouncementPlaying = false;

        Debug.Log(
            "Official announced: Heat 8, when you are ready. Swimmers moving to blocks.",
            this);
    }

    private IEnumerator PlayStartingBlockAnnouncement()
    {
        startingBlockAnnouncementPlaying = true;

        if (secondOfficialAudioSource != null &&
            startingBlockAudioClip != null)
        {
            secondOfficialAudioSource.PlayOneShot(
                startingBlockAudioClip);

            yield return new WaitForSeconds(
                startingBlockAudioClip.length);
        }

        movingToStartingBlocks = true;

        for (int i = 0; i < swimmers.Length; i++)
            swimmers[i].MoveTo(startingBlocks[i]);

        startingBlockAnnouncementPlaying = false;

        Debug.Log(
            "Starting-block announcement finished. Swimmers moving out.",
            this);
    }

    private IEnumerator FadeInHeatThenAmbient()
    {
        // Implementation of the fade in logic for heat and ambient audio
        yield return null;
    }

    private void EndSimulation()
    {
        simulationEnded = true;

        if (simulationOverMessage != null)
            simulationOverMessage.SetActive(true);

        if (simulationOverAudioSource != null &&
            simulationOverAudioClip != null)
        {
            simulationOverAudioSource.PlayOneShot(
                simulationOverAudioClip);
        }

        Debug.Log("Simulation over. All swimmers are at their starting blocks.", this);
    }
}