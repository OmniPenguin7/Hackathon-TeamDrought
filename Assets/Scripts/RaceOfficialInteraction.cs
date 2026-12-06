using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RaceOfficialInteraction : MonoBehaviour
{
    [Header("Player detection")]
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider interactionArea;

    [Header("UI")]
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private InputField accreditationInput;
    [SerializeField] private Button handOverButton;
    [SerializeField] private Text responseText;
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("Official audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip requestAudio;
    [SerializeField] private AudioClip laneFourAudio;

    private bool playerIsInside;
    private bool interactionComplete;
    private Coroutine fadeCoroutine;

    private void Start()
    {
        if (interactionArea == null)
            interactionArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (canvasGroup == null && interactionCanvas != null)
            canvasGroup = interactionCanvas.GetComponent<CanvasGroup>();

        if (handOverButton != null)
            handOverButton.onClick.AddListener(HandOverAccreditation);

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        HideCanvasImmediately();
    }

    private void Update()
    {
        if (player == null || interactionArea == null || interactionComplete)
            return;

        bool currentlyInside = IsPlayerInsideArea();

        if (currentlyInside && !playerIsInside)
            StartInteraction();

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

    private void StartInteraction()
    {
        interactionCanvas.SetActive(true);

        if (handOverButton != null)
            handOverButton.interactable = true;

        if (responseText != null)
            responseText.gameObject.SetActive(false);

        StartFade(1f);

        if (audioSource != null && requestAudio != null)
            audioSource.PlayOneShot(requestAudio);
    }

    private void HandOverAccreditation()
    {
        if (accreditationInput == null ||
            string.IsNullOrWhiteSpace(accreditationInput.text))
        {
            responseText.text = "Please enter your accreditation.";
            responseText.gameObject.SetActive(true);
            return;
        }

        interactionComplete = true;

        if (handOverButton != null)
            handOverButton.interactable = false;

        responseText.text =
            "Thank you. Make your way over to chair 4.";

        responseText.gameObject.SetActive(true);

        if (audioSource != null && laneFourAudio != null)
            audioSource.PlayOneShot(laneFourAudio);
    }

    private void HideCanvas()
    {
        StartFade(0f);
    }

    private void HideCanvasImmediately()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (interactionCanvas != null)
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
        if (canvasGroup == null)
            yield break;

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

        if (targetAlpha == 0f && interactionCanvas != null)
            interactionCanvas.SetActive(false);

        fadeCoroutine = null;
    }
}