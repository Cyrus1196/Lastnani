using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    public string gameSceneName = "Game";

    public void Play()
    {
        // Safety: make sure a weapon was selected
        if (!PlayerPrefs.HasKey("SelectedWeapon"))
        {
            Debug.Log("No weapon selected, defaulting to Bat");
            PlayerPrefs.SetString("SelectedWeapon", "Bat");
        }

        SceneManager.LoadScene(gameSceneName);
    }
}