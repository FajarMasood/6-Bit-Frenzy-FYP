using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Dropdown profileDropDown;
    private List<string> profiles = new List<string>();
    private void Awake()
    {
        LoadExistingProfiles();
    }
    public void LoadExistingProfiles()
    {
        string[] files = Directory.GetFiles(Application.persistentDataPath, "*.json");
        foreach (string file in files)
        {
            string profileName = Path.GetFileNameWithoutExtension(file);
            Debug.Log("Found Profile: " + profileName);
            profiles.Add(profileName);
            // Add logic to display these profiles in the UI for selection

        }

        if (files.Length == 0)
        {
            Debug.Log("No Profile");
        }
        foreach (var item in profiles)
        {
            Debug.Log(item);
        }

        if (profiles.Count > 0)
        {
            continueButton.interactable = true;
            profileDropDown.AddOptions(profiles);
        }
        else
        {
            continueButton.interactable = false;

        }
    }
}
