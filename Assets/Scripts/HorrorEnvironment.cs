using UnityEngine;

public class HorrorEnvironment : MonoBehaviour
{
    public Color fogColor =
        new Color(0.035f, 0.025f, 0.04f);

    public float fogDensity = 0.035f;

    public Color ambientColor =
        new Color(0.12f, 0.10f, 0.14f);

    void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        RenderSettings.ambientMode =
            UnityEngine.Rendering.AmbientMode.Flat;

        RenderSettings.ambientLight = ambientColor;
    }
}
