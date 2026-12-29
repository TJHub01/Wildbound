using UnityEngine;

public class MainMenuLoadButton : MonoBehaviour
{
    public void LoadSavedGame()
    {
        Debug.Log("LOAD BUTTON PRESSED!");

        if (WildboundSaveManager.Instance != null)
        {
            WildboundSaveManager.Instance.LoadGame();
        }
        else
        {
            Debug.LogError(
                "WildboundSaveManager instance not found!"
            );
        }
    }
}