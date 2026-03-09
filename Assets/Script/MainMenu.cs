using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Weapon Selection UI")]
    public GameObject weaponSelectPanel;

    private bool weaponChosen = false;

    // ======================
    // PLAY BUTTON
    // ======================
    public void PlayGame()
    {
        weaponSelectPanel.SetActive(true);
    }

    // ======================
    // WEAPON CHOICES
    // ======================
    public void ChooseBat()
    {
        GameManager.Instance.selectedWeapon = GameManager.WeaponChoice.Bat;
        weaponChosen = true;
        Debug.Log("Bat selected");
    }

    public void ChooseCrowbar()
    {
        GameManager.Instance.selectedWeapon = GameManager.WeaponChoice.Crowbar;
        weaponChosen = true;
        Debug.Log("Crowbar selected");
    }

    // ======================
    // CONFIRM & START GAME
    // ======================
    public void ConfirmWeaponAndStart()
    {
        if (!weaponChosen)
        {
            Debug.Log("Please select a weapon first!");
            return;
        }

        SceneManager.LoadScene("Game");
    }

    // ======================
    // QUIT BUTTON
    // ======================
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}