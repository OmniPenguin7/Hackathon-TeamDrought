using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SwimmerMeetingInteraction : MonoBehaviour
{
    [Header("Player detection")]
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider interactionArea;

    [Header("UI")]
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button meetButton;
    [SerializeField] private GameObject formPanel;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField accreditationInput;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_Text responseText;
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("Swimmer audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip introductionAudio;
    [SerializeField] private AudioClip laneAssignmentAudio;

    private bool playerIsInside;
    private Coroutine fadeCoroutine;

    private void Start()
    {
        if (interactionArea == null)
            interactionArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (canvasGroup == null && interactionCanvas != null)
            canvasGroup = interactionCanvas.GetComponent<CanvasGroup>();

        meetButton.onClick.AddListener(ShowForm);
        submitButton.onClick.AddListener(SubmitDetails);

        HideCanvasImmediately();
    }

    private void Update()
    {
        if (player == null || interactionArea == null)
            return;

        bool currentlyInside = IsPlayerInsideArea();

        if (currentlyInside && !playerIsInside)
            ShowCanvas();

        if (!currentlyInside && playerIsInside)
            HideCanvas();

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

    private void ShowCanvas()
    {
        interactionCanvas.SetActive(true);

        meetButton.gameObject.SetActive(true);
        formPanel.SetActive(false);
        responseText.gameObject.SetActive(false);

        StartFade(1f);
    }

    private void HideCanvas()
    {
        StartFade(0f);
    }

    private void ShowForm()
    {
        meetButton.gameObject.SetActive(false);
        formPanel.SetActive(true);
        responseText.gameObject.SetActive(false);

        if (audioSource != null && introductionAudio != null)
            audioSource.PlayOneShot(introductionAudio);
    }

    private void SubmitDetails()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text) ||
            string.IsNullOrWhiteSpace(accreditationInput.text))
        {
            responseText.text = "Please enter your name and accreditation.";
            responseText.gameObject.SetActive(true);
            return;
        }

        responseText.text =
            "Nice to meet you, " + nameInput.text +
            ". Your accreditation is confirmed. " +
            "You are in lane 4.";

        responseText.gameObject.SetActive(true);
        submitButton.interactable = false;

        if (audioSource != null && laneAssignmentAudio != null)
            audioSource.PlayOneShot(laneAssignmentAudio);
    }

    private void HideCanvasImmediately()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        interactionCanvas.SetActive(false);
    }

    private void StartFade(float targetAlpha)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeCanvas(targetAlpha));
    }

    private IEnumerator FadeCanvas(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsedTime = 0f;

        canvasGroup.interactable = targetAlpha > 0f;
        canvasGroup.blocksRaycasts = targetAlpha > 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsedTime / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (targetAlpha == 0f)
            interactionCanvas.SetActive(false);

        fadeCoroutine = null;
    }
}
