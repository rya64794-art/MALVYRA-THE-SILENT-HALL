
using UnityEngine;

public class UnknownSoundMemory : MonoBehaviour
{
    public UnknownInvestigationController investigation;

    public float minimumSoundLevel = 8f;

    private Vector3 lastSoundPosition;
    private bool hasHeardSound = false;

    public void RegisterSound(
        Vector3 soundPosition,
        float soundLevel)
    {
        if (soundLevel < minimumSoundLevel)
            return;

        lastSoundPosition = soundPosition;
        hasHeardSound = true;

        if (investigation != null)
        {
            investigation.HearSound(
                lastSoundPosition
            );
        }

        Debug.Log("THE UNKNOWN MENGINGAT SUARA PEMAIN...");
    }

    public Vector3 GetLastSoundPosition()
    {
        return lastSoundPosition;
    }

    public bool HasHeardSound()
    {
        return hasHeardSound;
    }

    public void ClearSoundMemory()
    {
        hasHeardSound = false;
        lastSoundPosition = Vector3.zero;
    }
}
