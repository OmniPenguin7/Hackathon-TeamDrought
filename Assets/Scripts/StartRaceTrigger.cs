using UnityEngine;

public class StartRaceTrigger : MonoBehaviour
{
    [SerializeField] private SwimmerGroupController swimmerGroup;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (swimmerGroup == null)
        {
            Debug.LogError("Swimmer Group is not assigned.", this);
            return;
        }

        //swimmerGroup.StartRace();
        gameObject.SetActive(false);
    }
}