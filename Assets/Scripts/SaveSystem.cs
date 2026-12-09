
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static void SaveGame(
        int chapter,
        int health,
        Vector3 position)
    {
        PlayerPrefs.SetInt("Chapter", chapter);
        PlayerPrefs.SetInt("Health", health);

        PlayerPrefs.SetFloat("PlayerX", position.x);
        PlayerPrefs.SetFloat("PlayerY", position.y);
        PlayerPrefs.SetFloat("PlayerZ", position.z);

        PlayerPrefs.SetInt("HasSave", 1);

        PlayerPrefs.Save();

        Debug.Log("GAME BERHASIL DISIMPAN");
    }

    public static bool HasSavedGame()
    {
        return PlayerPrefs.GetInt("HasSave", 0) == 1;
    }

    public static Vector3 LoadPosition()
    {
        return new Vector3(
            PlayerPrefs.GetFloat("PlayerX", 0),
            PlayerPrefs.GetFloat("PlayerY", 0),
            PlayerPrefs.GetFloat("PlayerZ", 0)
        );
    }

    public static int LoadChapter()
    {
        return PlayerPrefs.GetInt("Chapter", 1);
    }

    public static int LoadHealth()
    {
        return PlayerPrefs.GetInt("Health", 100);
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey("Chapter");
        PlayerPrefs.DeleteKey("Health");
        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");
        PlayerPrefs.DeleteKey("HasSave");

        PlayerPrefs.Save();
    }
}
