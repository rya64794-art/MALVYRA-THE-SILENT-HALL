
using UnityEngine;

public class PuzzleController : MonoBehaviour
{
    public string correctCode = "1947";

    public GameObject puzzlePanel;
    public GameObject unlockedDoor;

    private bool isSolved = false;

    void Start()
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);
    }

    public void CheckCode(string enteredCode)
    {
        if (isSolved)
            return;

        if (enteredCode == correctCode)
        {
            isSolved = true;

            if (unlockedDoor != null)
                unlockedDoor.SetActive(false);

            if (puzzlePanel != null)
                puzzlePanel.SetActive(false);

            Debug.Log("TEKA-TEKI BERHASIL DIPECAHKAN!");
        }
        else
        {
            Debug.Log("KODE SALAH! COBA LAGI...");
        }
    }

    public void OpenPuzzle()
    {
        if (!isSolved && puzzlePanel != null)
            puzzlePanel.SetActive(true);
    }
}
