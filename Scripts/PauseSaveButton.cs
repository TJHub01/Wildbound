using UnityEngine;

public class PauseSaveButton : MonoBehaviour
{
    public void SaveGame()
    {
        if (WildboundSaveManager.Instance != null)
        {
            WildboundSaveManager.Instance.SaveGame();
        }
        else
        {
            Debug.LogError(
                "WildboundSaveManager not found! Start from Main Menu."
            );
        }
    }
}