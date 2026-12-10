using UnityEngine;

public class MainMenuUIController : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        SetPanel(mainMenuPanel);
    }

    public void OpenDifficulty()
    {
        SetPanel(difficultyPanel);
    }

    public void OpenSettings()
    {
        SetPanel(settingsPanel);
    }

    public void OpenCredits()
    {
        SetPanel(creditsPanel);
    }

    public void BackToMainMenu()
    {
        ShowMainMenu();
    }

    void SetPanel(GameObject selectedPanel)
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(
                selectedPanel == mainMenuPanel
            );

        if (difficultyPanel != null)
            difficultyPanel.SetActive(
                selectedPanel == difficultyPanel
            );

        if (settingsPanel != null)
            settingsPanel.SetActive(
                selectedPanel == settingsPanel
            );

        if (creditsPanel != null)
            creditsPanel.SetActive(
                selectedPanel == creditsPanel
            );
    }
}

