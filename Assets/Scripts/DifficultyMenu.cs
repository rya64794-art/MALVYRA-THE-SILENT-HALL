
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DifficultyMenu : MonoBehaviour
{
    public Text selectedModeText;
    public Text descriptionText;

    public string gameScene = "Chapter1";

    private DifficultyManager.Difficulty selectedDifficulty;

    void Start()
    {
        if (DifficultyManager.Instance != null)
        {
            selectedDifficulty =
                DifficultyManager.Instance.currentDifficulty;
        }
        else
        {
            selectedDifficulty =
                DifficultyManager.Difficulty.Normal;
        }

        RefreshSelectedMode();
    }

    public void SelectStory()
    {
        SelectMode(
            DifficultyManager.Difficulty.Story,
            "STORY MODE",
            "Monster lebih lambat, baterai lebih awet, dan tantangan lebih ringan."
        );
    }

    public void SelectNormal()
    {
        SelectMode(
            DifficultyManager.Difficulty.Normal,
            "NORMAL MODE",
            "Pengalaman bertahan hidup yang seimbang."
        );
    }

    public void SelectHard()
    {
        SelectMode(
            DifficultyManager.Difficulty.Hard,
            "HARD MODE",
            "Monster lebih cepat, lebih peka, dan sumber daya lebih terbatas."
        );
    }

    public void SelectNightmare()
    {
        if (DifficultyManager.Instance == null ||
            !DifficultyManager.Instance.nightmareUnlocked)
        {
            if (descriptionText != null)
                descriptionText.text =
                    "NIGHTMARE MODE TERKUNCI! SELESAIKAN GAME SEKALI.";

            return;
        }

        SelectMode(
            DifficultyManager.Difficulty.Nightmare,
            "NIGHTMARE MODE",
            "Tantangan tertinggi. Bersiaplah menghadapi pengalaman paling sulit."
        );
    }

    void SelectMode(
        DifficultyManager.Difficulty difficulty,
        string modeName,
        string description)
    {
        selectedDifficulty = difficulty;

        if (selectedModeText != null)
            selectedModeText.text = modeName;

        if (descriptionText != null)
            descriptionText.text = description;
    }

    void RefreshSelectedMode()
    {
        switch (selectedDifficulty)
        {
            case DifficultyManager.Difficulty.Story:
                SelectStory();
                break;

            case DifficultyManager.Difficulty.Hard:
                SelectHard();
                break;

            case DifficultyManager.Difficulty.Nightmare:
                SelectNightmare();
                break;

            default:
                SelectNormal();
                break;
        }
    }

    public void StartGame()
    {
        if (DifficultyManager.Instance == null)
        {
            Debug.LogError(
                "DIFFICULTY MANAGER BELUM DIPASANG!"
            );
            return;
        }

        DifficultyManager.Instance.SetDifficulty(
            selectedDifficulty
        );

        SceneManager.LoadScene(gameScene);
    }
}
