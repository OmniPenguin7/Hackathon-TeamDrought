using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoachAudioInteraction : MonoBehaviour
{
    [Header("Player detection")]
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider interactionArea;

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private Button speakButton;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("Coach audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip coachAudioClip;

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

        if (canvasGroup == null && interactionCanvas != null)
            canvasGroup = interactionCanvas.AddComponent<CanvasGroup>();

        if (speakButton != null)
        {
            speakButton.onClick.RemoveListener(PlayCoachAudio);
            speakButton.onClick.AddListener(PlayCoachAudio);
        }

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        HideInteractionImmediately();
    }

    private void Update()
    {
        if (player == null || interactionArea == null)
            return;

        bool currentlyInside = IsPlayerInsideArea();

        if (currentlyInside && !playerIsInside)
            ShowInteraction();

        if (!currentlyInside && playerIsInside)
            HideInteraction();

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

    private void ShowInteraction()
    {
        if (interactionCanvas != null)
            interactionCanvas.SetActive(true);

        if (speakButton != null)
        {
            speakButton.gameObject.SetActive(true);
            speakButton.interactable = true;
        }

        StartFade(1f);
    }

    private void HideInteraction()
    {
        if (speakButton != null)
        {
            speakButton.interactable = false;
        }

        StartFade(0f);
    }

    private void HideInteractionImmediately()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (interactionCanvas != null)
            interactionCanvas.SetActive(false);

        if (speakButton != null)
            speakButton.interactable = false;
    }

    private void PlayCoachAudio()
    {
        if (audioSource == null || coachAudioClip == null)
        {
            Debug.LogWarning("Coach audio is not assigned.", this);
            return;
        }

        if (audioSource.isPlaying)
            return;

        if (speakButton != null)
            speakButton.interactable = false;

        audioSource.PlayOneShot(coachAudioClip);
        StartCoroutine(WaitForAudioToFinish());
    }

    private IEnumerator WaitForAudioToFinish()
    {
        yield return new WaitForSeconds(coachAudioClip.length);

        if (speakButton != null && playerIsInside)
            speakButton.interactable = true;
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

        float startingAlpha = canvasGroup.alpha;
        float elapsedTime = 0f;

        canvasGroup.interactable = targetAlpha > 0f;
        canvasGroup.blocksRaycasts = targetAlpha > 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startingAlpha,
                targetAlpha,
                elapsedTime / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (targetAlpha <= 0f && interactionCanvas != null)
            interactionCanvas.SetActive(false);

        fadeCoroutine = null;
    }
}
