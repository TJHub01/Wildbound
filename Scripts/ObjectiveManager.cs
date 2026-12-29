using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    public TMP_Text objectiveText;

    public string CurrentObjective { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (WildboundSaveManager.TryConsumeLoadedObjective(
            out string savedObjective))
        {
            SetObjective(savedObjective);
            return;
        }

        if (currentScene == "scene2_plant tree")
        {
            SetObjective("Plant the Tree");
        }
        else
        {
            SetObjective("Talk to Ranger");
        }
    }

    public void SetObjective(string objective)
    {
        CurrentObjective = objective;

        if (objectiveText != null)
        {
            objectiveText.text = "Objective:\n" + objective;
        }
    }
}
