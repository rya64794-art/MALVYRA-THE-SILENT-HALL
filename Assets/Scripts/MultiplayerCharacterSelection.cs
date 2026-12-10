using UnityEngine;

public class MultiplayerCharacterSelection : MonoBehaviour
{
    [Header("Character Selection")]
    public string[] characterNames =
    {
        "Alex",
        "Ethan",
        "Noah",
        "Ryan",
        "Lucas",
        "Mason",
        "Daniel"
    };

    public int selectedCharacterIndex = 0;

    public string SelectedCharacter
    {
        get
        {
            if (characterNames == null ||
                characterNames.Length == 0)
                return "Unknown";

            selectedCharacterIndex = Mathf.Clamp(
                selectedCharacterIndex,
                0,
                characterNames.Length - 1
            );

            return characterNames[selectedCharacterIndex];
        }
    }

    public void SelectCharacter(int index)
    {
        if (characterNames == null ||
            index < 0 ||
            index >= characterNames.Length)
            return;

        selectedCharacterIndex = index;

        Debug.Log("Selected character: " +
                  SelectedCharacter);
    }

    public void NextCharacter()
    {
        if (characterNames == null ||
            characterNames.Length == 0)
            return;

        selectedCharacterIndex =
            (selectedCharacterIndex + 1) %
            characterNames.Length;
    }

    public void PreviousCharacter()
    {
        if (characterNames == null ||
            characterNames.Length == 0)
            return;

        selectedCharacterIndex =
            (selectedCharacterIndex - 1 +
             characterNames.Length) %
            characterNames.Length;
    }
}
