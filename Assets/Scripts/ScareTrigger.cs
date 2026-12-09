using UnityEngine;

public class ScareTrigger : MonoBehaviour
{
    public JumpScareController scareController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (scareController != null)
            {
                scareController.TriggerScare();
            }

            gameObject.SetActive(false);
        }
    }
}
