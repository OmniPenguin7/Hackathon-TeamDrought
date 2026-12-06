using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SimpleRaceOfficial : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider interactionArea;
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private Button handOverButton;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip requestAudio;
    [SerializeField] private AudioClip laneFourAudio;

    private bool playerIsInside;
    private bool interactionComplete;
    private Coroutine buttonCoroutine;

    private void Start()
    {
        if (interactionArea == null)
            interactionArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        interactionCanvas.SetActive(false);
        handOverButton.gameObject.SetActive(false);

        handOverButton.onClick.AddListener(HandOverAccreditation);

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void Update()
    {
        if (player == null || interactionArea == null || interactionComplete)
            return;

        bool currentlyInside = IsPlayerInsideArea();

        if (currentlyInside && !playerIsInside)
            StartInteraction();

        if (!currentlyInside && playerIsInside)
        {
            if (buttonCoroutine != null)
                StopCoroutine(buttonCoroutine);

            interactionCanvas.SetActive(false);
            handOverButton.gameObject.SetActive(false);
        }

        playerIsInside = currentlyInside;
    }

    private bool IsPlayerInsideArea()
    {
        Vector3 localPosition =
            interactionArea.transform.InverseTransformPoint(player.position) -
            interactionArea.center;

        Vector3 halfSize = interactionArea.size * 0.5f;

        return Mathf.Abs(localPosition.x) <= halfSize.x &&
               Mathf.Abs(localPosition.z) <= halfSize.z;
    }

    private void StartInteraction()
    {
        interactionCanvas.SetActive(false);
        handOverButton.gameObject.SetActive(false);

        if (audioSource != null && requestAudio != null)
        {
            audioSource.PlayOneShot(requestAudio);
            buttonCoroutine = StartCoroutine(
                ShowButtonAfterAudio(requestAudio.length));
        }
        else
        {
            ShowHandOverButton();
        }
    }

    private IEnumerator ShowButtonAfterAudio(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (playerIsInside && !interactionComplete)
            ShowHandOverButton();
    }

    private void ShowHandOverButton()
    {
        interactionCanvas.SetActive(true);
        handOverButton.gameObject.SetActive(true);
        handOverButton.interactable = true;
    }

    private void HandOverAccreditation()
    {
        interactionComplete = true;
        handOverButton.interactable = false;
        interactionCanvas.SetActive(false);

        if (audioSource != null && laneFourAudio != null)
            audioSource.PlayOneShot(laneFourAudio);
    }
}