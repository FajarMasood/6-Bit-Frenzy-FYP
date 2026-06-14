using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class PlayerProfile
{
    public string playerName;
    public int coins;

    public PlayerProfile(string name)
    {
        playerName = name;
        coins = 0;
    }
}

public class ProfileManager : MonoBehaviour
{
    public static ProfileManager Instance;

    public PlayerProfile currentProfile;

    [Header("UI References")]
    public InputField nameInputField;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Called from "Create" button
    public void OnCreateProfile()
    {
        //btnsound.Instance.PlayButtonSound();  

        string name = nameInputField.text;

        if (string.IsNullOrEmpty(name))
        {
            Debug.LogWarning("Player name is empty.");
            return;
        }
        //if (name == " "){
           // Debug.LogError("you cant space ");
       // }

        CreateProfile(name);
        
        
    }

 public void CreateProfile(string name)
{
    List<string> savedNames = GetAllSavedProfileNames();

    if (savedNames.Contains(name))
    {
        Debug.LogError("A profile with this name already exists!");
        return;
    }
    else 
    {
         currentProfile = new PlayerProfile(name);

    SaveProfile();
    SaveProfileNameToList(name);
    SceneManager.LoadScene("Pannel");
    }

   
}

    public void SaveProfile()
    {
        if (currentProfile != null)
        {
            string json = JsonUtility.ToJson(currentProfile);
            PlayerPrefs.SetString("Profile_" + currentProfile.playerName, json);
            PlayerPrefs.Save();
        }
    }

    public void LoadProfile(string name)
    {
        string json = PlayerPrefs.GetString("Profile_" + name);
        if (!string.IsNullOrEmpty(json))
        {
            currentProfile = JsonUtility.FromJson<PlayerProfile>(json);
        }
    }

    public List<string> GetAllSavedProfileNames()
    {
        string raw = PlayerPrefs.GetString("ProfileNames", "");
        if (string.IsNullOrEmpty(raw))
            return new List<string>();

        return new List<string>(raw.Split('|'));
    }

    public void SaveProfileNameToList(string name)
    {
        string existing = PlayerPrefs.GetString("ProfileNames", "");
        List<string> names = new List<string>(existing.Split('|'));

        if (!names.Contains(name))
        {
            names.Add(name);
            string newList = string.Join("|", names);
            PlayerPrefs.SetString("ProfileNames", newList);
            PlayerPrefs.Save();
        }
    }

    public void DeleteProfile(string name)
    {
        PlayerPrefs.DeleteKey("Profile_" + name);

        List<string> names = GetAllSavedProfileNames();
        names.Remove(name);

        string updatedList = string.Join("|", names);
        PlayerPrefs.SetString("ProfileNames", updatedList);
        PlayerPrefs.Save();
    }

    public void ClearAllProfiles()
    {
        List<string> names = GetAllSavedProfileNames();
        foreach (string name in names)
        {
            PlayerPrefs.DeleteKey("Profile_" + name);
        }

        PlayerPrefs.DeleteKey("ProfileNames");
        PlayerPrefs.Save();
    }

    public void AddCoins(int amount)
    {
        if (currentProfile != null)
        {
            currentProfile.coins += amount;
            SaveProfile();
        }
    }

    // ✅ Back button sound + scene
    public void BackToMenu()
    {
        btnsound.Instance.PlayButtonSound();
        SceneManager.LoadScene("Menu");
    }
}
