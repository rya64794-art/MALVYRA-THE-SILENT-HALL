
using UnityEngine;
using System.Collections;

public class GhostAppearance : MonoBehaviour
{
    public Renderer ghostRenderer;
    public float visibleTime = 3f;
    public float invisibleTime = 5f;

    private bool isVisible = true;

    void Start()
    {
        StartCoroutine(GhostCycle());
    }

    IEnumerator GhostCycle()
    {
        while (true)
        {
            SetGhostVisible(true);
            yield return new WaitForSeconds(visibleTime);

            SetGhostVisible(false);
            yield return new WaitForSeconds(invisibleTime);
        }
    }

    void SetGhostVisible(bool visible)
    {
        isVisible = visible;

        if (ghostRenderer != null)
            ghostRenderer.enabled = visible;
    }
}
