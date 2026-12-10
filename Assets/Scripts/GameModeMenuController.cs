using UnityEngine;

public class GameModeMenuController : MonoBehaviour
{
    public enum GameMode
    {
        SinglePlayer,
        Multiplayer
    }

    public static GameMode SelectedMode =
        GameMode.SinglePlayer;

    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;
    public GameObject multiplayerPanel;

    public void SelectSinglePlayer()
    {
        SelectedMode = GameMode.SinglePlayer;

        PlayerPrefs.SetInt("SelectedGameMode", 0);
        PlayerPrefs.Save();

        ShowPanel(difficultyPanel);
    }

    public void SelectMultiplayer()
    {
        SelectedMode = GameMode.Multiplayer;

        PlayerPrefs.SetInt("SelectedGameMode", 1);
        PlayerPrefs.Save();

        ShowPanel(multiplayerPanel);
    }

    public void BackToMainMenu()
    {
        ShowPanel(mainMenuPanel);
    }

    void ShowPanel(GameObject selectedPanel)
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(
                selectedPanel == mainMenuPanel
            );

        if (difficultyPanel != null)
            difficultyPanel.SetActive(
                selectedPanel == difficultyPanel
            );

        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(
                selectedPanel == multiplayerPanel
            );
    }
}
