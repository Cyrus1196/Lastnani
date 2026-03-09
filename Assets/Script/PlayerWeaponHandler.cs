using UnityEngine;

public class PlayerWeaponHandler : MonoBehaviour
{
    public GameObject bat;
    public GameObject crowbar;

    void Start()
    {
        string weapon = PlayerPrefs.GetString("SelectedWeapon", "Bat");

        // Disable both first
        bat.SetActive(false);
        crowbar.SetActive(false);

        // Activate selected weapon
        if (weapon == "Bat")
        {
            bat.SetActive(true);
        }
        else if (weapon == "Crowbar")
        {
            crowbar.SetActive(true);
        }
    }
}