using UnityEngine;

public class KeyController : MonoBehaviour
{
    public static bool hasKey = false;

    public void CollectKey()
    {
        hasKey = true;
        gameObject.SetActive(false);
    }

    public static void ResetKey()
    {
        hasKey = false;
    }
}
