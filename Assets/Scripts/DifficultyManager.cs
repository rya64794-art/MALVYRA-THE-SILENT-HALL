
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public enum Difficulty
    {
        Story,
        Normal,
        Hard,
        Nightmare
    }

    public static DifficultyManager Instance;

    public Difficulty currentDifficulty =
        Difficulty.Normal;

    public bool nightmareUnlocked = false;

    public float MonsterSpeedMultiplier { get; private set; }
    public float DetectionMultiplier { get; private set; }
    public float HearingMultiplier { get; private set; }
    public float BatteryDrainMultiplier { get; private set; }
    public float StaminaDrainMultiplier { get; private set; }

    private const string DifficultyKey = "GameDifficulty";
    private const string NightmareKey = "NightmareUnlocked";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        nightmareUnlocked =
            PlayerPrefs.GetInt(NightmareKey, 0) == 1;

        LoadDifficulty();
    }

    public void SetDifficulty(Difficulty difficulty)
    {
        if (difficulty == Difficulty.Nightmare &&
            !nightmareUnlocked)
        {
            Debug.Log("NIGHTMARE MODE MASIH TERKUNCI!");
            return;
        }

        currentDifficulty = difficulty;

        PlayerPrefs.SetInt(
            DifficultyKey,
            (int)currentDifficulty
        );

        PlayerPrefs.Save();

        ApplyDifficulty();
    }

    void LoadDifficulty()
    {
        int savedDifficulty =
            PlayerPrefs.GetInt(
                DifficultyKey,
                (int)Difficulty.Normal
            );

        if (savedDifficulty < 0 ||
            savedDifficulty > 3)
        {
            savedDifficulty = (int)Difficulty.Normal;
        }

        currentDifficulty = (Difficulty)savedDifficulty;

        if (currentDifficulty == Difficulty.Nightmare &&
            !nightmareUnlocked)
        {
            currentDifficulty = Difficulty.Normal;
        }

        ApplyDifficulty();
    }

    void ApplyDifficulty()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Story:
                MonsterSpeedMultiplier = 0.75f;
                DetectionMultiplier = 0.65f;
                HearingMultiplier = 0.65f;
                BatteryDrainMultiplier = 0.6f;
                StaminaDrainMultiplier = 0.7f;
                break;

            case Difficulty.Normal:
                MonsterSpeedMultiplier = 1f;
                DetectionMultiplier = 1f;
                HearingMultiplier = 1f;
                BatteryDrainMultiplier = 1f;
                StaminaDrainMultiplier = 1f;
                break;

            case Difficulty.Hard:
                MonsterSpeedMultiplier = 1.25f;
                DetectionMultiplier = 1.3f;
                HearingMultiplier = 1.35f;
                BatteryDrainMultiplier = 1.4f;
                StaminaDrainMultiplier = 1.25f;
                break;

            case Difficulty.Nightmare:
                MonsterSpeedMultiplier = 1.5f;
                DetectionMultiplier = 1.6f;
                HearingMultiplier = 1.7f;
                BatteryDrainMultiplier = 1.8f;
                StaminaDrainMultiplier = 1.5f;
                break;
        }
    }

    public void UnlockNightmare()
    {
        nightmareUnlocked = true;

        PlayerPrefs.SetInt(NightmareKey, 1);
        PlayerPrefs.Save();

        Debug.Log("NIGHTMARE MODE BERHASIL DIBUKA!");
    }

    public string GetDifficultyName()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Story:
                return "STORY MODE";

            case Difficulty.Normal:
                return "NORMAL MODE";

            case Difficulty.Hard:
                return "HARD MODE";

            case Difficulty.Nightmare:
                return "NIGHTMARE MODE";

            default:
                return "NORMAL MODE";
        }
    }
}
