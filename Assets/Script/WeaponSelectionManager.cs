using UnityEngine;

public class WeaponSelectionManager : MonoBehaviour
{
    public static WeaponSelectionManager Instance;

    private WeaponButton currentSelected;

    public string SelectedWeaponID;

    void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved weapon
        SelectedWeaponID = PlayerPrefs.GetString("SelectedWeapon", "Bat");
    }

    public void SelectWeapon(WeaponButton weapon)
    {
        if (weapon == null)
            return;

        // Deselect previous
        if (currentSelected != null)
            currentSelected.SetSelected(false);

        // Select new
        currentSelected = weapon;
        currentSelected.SetSelected(true);

        // Save weapon
        SelectedWeaponID = weapon.weaponID;
        PlayerPrefs.SetString("SelectedWeapon", SelectedWeaponID);
        PlayerPrefs.Save();

        Debug.Log("Selected Weapon: " + SelectedWeaponID);
    }

    // Optional helper
    public string GetSelectedWeapon()
    {
        return PlayerPrefs.GetString("SelectedWeapon", "Bat");
    }
}