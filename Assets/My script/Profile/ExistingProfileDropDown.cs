using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ExistingProfileDropdown : MonoBehaviour
{
    public Dropdown profileDropdown;

    private List<string> profileNames = new List<string>();

    void Start()
    {
        PopulateDropdown();
    }

    void PopulateDropdown()
    {
        if (ProfileManager.Instance == null)
        {
            Debug.LogError("ProfileManager.Instance missing hai scene me!");
            return;
        }

        profileNames = ProfileManager.Instance.GetAllSavedProfileNames();
        profileDropdown.ClearOptions();

        if (profileNames.Count > 0)
        {
            profileDropdown.AddOptions(profileNames);
        }
    }

    // ✅ Ye tab chalega jab Continue button dabao
 public void OnContinuePressed()
{
    if (profileNames.Count == 0) return;

    string selectedName = profileNames[profileDropdown.value];

    // Load selected profile
    ProfileManager.Instance.LoadProfile(selectedName);

    // ✅ Condition check
    if (ProfileManager.Instance.currentProfile != null)
    {
        Debug.Log("Profile loaded: " + ProfileManager.Instance.currentProfile.playerName);
    }
    else
    {
        Debug.LogError("Profile failed to load!");
    }

    // Load the game selection panel
    SceneManager.LoadScene("Pannel");
}
}
