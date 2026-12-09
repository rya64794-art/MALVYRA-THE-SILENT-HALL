using UnityEngine;
using UnityEngine.UI;

public class MessageTrigger : MonoBehaviour
{
    public GameObject messagePanel;
    public Text messageText;

    [TextArea(2, 5)]
    public string message =
        "JANGAN PERCAYA SUARA YANG MEMANGGIL NAMAMU...";

    private bool hasShown = false;

    void Start()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasShown || !other.CompareTag("Player"))
            return;

        hasShown = true;

        if (messageText != null)
            messageText.text = message;

        if (messagePanel != null)
            messagePanel.SetActive(true);
    }
}
