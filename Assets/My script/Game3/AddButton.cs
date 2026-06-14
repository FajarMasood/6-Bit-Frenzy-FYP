using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddButton : MonoBehaviour
{
    [SerializeField] private Transform puzzleField;    // Parent container (GridLayoutGroup etc.)
    [SerializeField] private GameObject buttonPrefab;  // Button prefab
    [SerializeField] private int buttonCount = 20;     // Number of buttons to create

    void Awake()
    {
        if (puzzleField == null || buttonPrefab == null)
        {
            Debug.LogError("PuzzleField or ButtonPrefab not assigned in the Inspector!");
            return;
        }

        // Clear old children if reloading scene
        foreach (Transform child in puzzleField)
        {
            Destroy(child.gameObject);
        }

        // Spawn buttons
        for (int i = 0; i < buttonCount; i++)
        {
            GameObject button = Instantiate(buttonPrefab, puzzleField);
            button.name = "Button_" + i;
        }
    }
}
