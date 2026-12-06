using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.UI;

public class OfficialAccreditationSocket : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip laneFourAudio;
    [SerializeField] private bool playOnlyOnce = true;
    [SerializeField] private Button handOverButton;
    [SerializeField] private GameObject accreditationPrompt;

    private bool audioHasPlayed;

    private void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();

        if (socket != null)
            socket.selectEntered.AddListener(OnAccreditationReceived);

        handOverButton.onClick.AddListener(HandOverAccreditation);
    }

    private void OnDestroy()
    {
        if (socket != null)
            socket.selectEntered.RemoveListener(OnAccreditationReceived);
    }

    private void OnAccreditationReceived(SelectEnterEventArgs eventArgs)
    {
        if (playOnlyOnce && audioHasPlayed)
            return;

        audioHasPlayed = true;

        if (accreditationPrompt != null)
            accreditationPrompt.SetActive(false);

        if (audioSource != null && laneFourAudio != null)
            audioSource.PlayOneShot(laneFourAudio);

        Debug.Log("Accreditation handed over. Lane four audio played.", this);
    }

    private void HandOverAccreditation()
    {
        handOverButton.interactable = false;
        // Implementation for handing over the accreditation
        Debug.Log("Handing over accreditation.", this);
    }
}