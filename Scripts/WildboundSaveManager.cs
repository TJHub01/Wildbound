using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WildboundSaveManager : MonoBehaviour
{
    public static WildboundSaveManager Instance;

    [Header("Scene Settings")]
    public string mainMenuSceneName;

    private string lastGameplayScene = "";
    private int checkpointPoints = 0;

    private static bool restoreCheckpoint = false;
    private static Vector3 savedPlayerPosition;
    private static bool savedOrangutanRescued;
    private static Vector3 savedOrangutanPosition;
    private static bool savedTreesPlanted;

    private static bool loadingSavedGame = false;
    private static int loadedPoints = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != mainMenuSceneName)
        {
            StartCoroutine(CaptureCheckpoint(scene.name));
        }
    }

    private IEnumerator CaptureCheckpoint(string sceneName)
    {
        yield return null;

        lastGameplayScene = sceneName;
        checkpointPoints = ConservationPoints.TotalPoints;

        if (TryRestoreCheckpoint(
            out Vector3 playerPosition,
            out bool orangutanRescued,
            out Vector3 orangutanPosition))
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                player.transform.position = playerPosition;
            }

            GameObject orangutanObject =
            GameObject.Find("Injured Orangutan");

                    OrangutanRescue orangutan = orangutanObject != null
                        ? orangutanObject.GetComponent<OrangutanRescue>()
                        : null;

            if (orangutan != null && orangutanRescued)
            {
                OrangutanFollow follow =
                    orangutan.GetComponent<OrangutanFollow>();

                // Temporarily stop following
                if (follow != null)
                    follow.enabled = false;

                // Restore rescued state
                orangutan.RestoreRescuedState();

                // Restore saved position
                orangutan.transform.position = orangutanPosition;

                Debug.Log(
                    "RESTORED ORANGUTAN POSITION: " +
                    orangutan.transform.position
                );

                // Resume following after restoration
                if (follow != null)
                    follow.enabled = true;
            }
            else
            {
                Debug.LogWarning(
                    "Orangutan not restored. Found: " +
                    (orangutan != null) +
                    " | Saved rescued state: " +
                    orangutanRescued
                );
            }

            if (sceneName == "scene2_plant tree" && savedTreesPlanted)
            {
                TreePlanting treePlanting =
                    FindAnyObjectByType<TreePlanting>();

                if (treePlanting != null)
                {
                    treePlanting.RestorePlantedState();
                }
            }

            Debug.Log("Wildbound checkpoint restored!");
        }
    }

    public static bool TryConsumeLoadedObjective(out string objective)
    {
        objective = "";

        if (!PlayerPrefs.HasKey("WB_SavedObjective"))
            return false;

        objective = PlayerPrefs.GetString("WB_SavedObjective");

        return !string.IsNullOrEmpty(objective);
    }

    public void SaveGame()
    {
        if (string.IsNullOrEmpty(lastGameplayScene))
        {
            Debug.LogWarning("No gameplay progress to save!");
            return;
        }

        PlayerPrefs.SetString(
            "WB_SavedScene", lastGameplayScene
        );

        PlayerPrefs.SetInt(
            "WB_SavedPoints", checkpointPoints
        );

        PlayerPrefs.SetInt("WB_HasSave", 1);

        if (ObjectiveManager.Instance != null)
        {
            PlayerPrefs.SetString(
                "WB_SavedObjective",
                ObjectiveManager.Instance.CurrentObjective
            );
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Vector3 position = player.transform.position;

            PlayerPrefs.SetFloat("WB_PlayerX", position.x);
            PlayerPrefs.SetFloat("WB_PlayerY", position.y);
            PlayerPrefs.SetFloat("WB_PlayerZ", position.z);
        }

        GameObject orangutanObject =
        GameObject.Find("Injured Orangutan");

            OrangutanRescue orangutan = orangutanObject != null
                ? orangutanObject.GetComponent<OrangutanRescue>()
                : null;

        if (orangutan != null)
        {
            Debug.Log(
                "SAVING ORANGUTAN | Rescued: " +
                orangutan.IsRescued +
                " | Position: " +
                orangutan.transform.position
            );

            PlayerPrefs.SetInt(
                "WB_OrangutanRescued",
                orangutan.IsRescued ? 1 : 0
            );

            Debug.Log(
                "SAVED RESCUE STATE: " +
                orangutan.IsRescued
            );

            Vector3 position = orangutan.transform.position;

            PlayerPrefs.SetFloat("WB_OrangutanX", position.x);
            PlayerPrefs.SetFloat("WB_OrangutanY", position.y);
            PlayerPrefs.SetFloat("WB_OrangutanZ", position.z);
        }

        TreePlanting treePlanting =
        FindAnyObjectByType<TreePlanting>();

        if (treePlanting != null)
        {
            PlayerPrefs.SetInt(
                "WB_TreesPlanted",
                treePlanting.IsPlanted ? 1 : 0
            );
        }

        PlayerPrefs.Save();

        Debug.Log("Wildbound Game Saved!");
    }

    public void LoadGame()
    {
        Debug.Log("LOAD GAME BUTTON CLICKED!");

        if (PlayerPrefs.GetInt("WB_HasSave", 0) != 1)
        {
            Debug.LogWarning("No saved game found!");
            return;
        }

        string savedScene =
            PlayerPrefs.GetString("WB_SavedScene");

        loadedPoints =
            PlayerPrefs.GetInt("WB_SavedPoints", 0);

        if (!Application.CanStreamedLevelBeLoaded(savedScene))
        {
            Debug.LogError("Saved scene is not in Build Profiles!");
            return;
        }

        savedPlayerPosition = new Vector3(
        PlayerPrefs.GetFloat("WB_PlayerX", 0f),
        PlayerPrefs.GetFloat("WB_PlayerY", 0f),
        PlayerPrefs.GetFloat("WB_PlayerZ", 0f)
);

        savedOrangutanRescued =
            PlayerPrefs.GetInt("WB_OrangutanRescued", 0) == 1;
        
        Debug.Log(
            "LOADED RESCUE STATE: " +
            savedOrangutanRescued
        );

        savedOrangutanPosition = new Vector3(
        PlayerPrefs.GetFloat("WB_OrangutanX", 0f),
        PlayerPrefs.GetFloat("WB_OrangutanY", 0f),
        PlayerPrefs.GetFloat("WB_OrangutanZ", 0f)
        );

        savedTreesPlanted =
        PlayerPrefs.GetInt("WB_TreesPlanted", 0) == 1;


        restoreCheckpoint = true;
        loadingSavedGame = true;

        SceneManager.LoadScene(savedScene);
    }

    public static bool TryConsumeLoadedPoints(out int points)
    {
        points = loadedPoints;

        if (!loadingSavedGame)
            return false;

        loadingSavedGame = false;
        return true;
    }

    public static bool TryRestoreCheckpoint(
    out Vector3 playerPosition,
    out bool orangutanRescued,
    out Vector3 orangutanPosition)
    {
        playerPosition = savedPlayerPosition;
        orangutanRescued = savedOrangutanRescued;
        orangutanPosition = savedOrangutanPosition;

        if (!restoreCheckpoint)
            return false;

        restoreCheckpoint = false;
        return true;
    }
}