using UnityEngine;

public class PlayerNoiseController : MonoBehaviour
{
    public float walkingNoise = 4f;
    public float runningNoise = 12f;
    public float crouchingNoise = 1f;

    public bool isRunning = false;
    public bool isCrouching = false;

    public float CurrentNoise
    {
        get
        {
            if (isCrouching)
                return crouchingNoise;

            if (isRunning)
                return runningNoise;

            return walkingNoise;
        }
    }

    public Vector3 NoisePosition
    {
        get { return transform.position; }
    }
}

