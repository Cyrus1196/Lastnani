using UnityEngine;
using UnityEngine.UI;

public class WeaponButton : MonoBehaviour
{
    public string weaponID; // "Bat" or "Crowbar"
    public Image highlightImage;

    private void Awake()
    {
        // Make sure highlight starts OFF
        if (highlightImage != null)
            highlightImage.enabled = false;
    }

    public void OnClick()
    {
        if (WeaponSelectionManager.Instance == null)
        {
            Debug.LogError("WeaponSelectionManager instance not found!");
            return;
        }

        WeaponSelectionManager.Instance.SelectWeapon(this);
    }

    public void SetSelected(bool selected)
    {
        if (highlightImage == null)
        {
            Debug.LogWarning("Highlight Image not assigned on " + gameObject.name);
            return;
        }

        highlightImage.enabled = selected;
    }
}