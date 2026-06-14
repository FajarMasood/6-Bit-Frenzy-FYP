using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MemoryGameSaveData
{
    public List<string> shuffledPuzzleNames;
    public List<bool> matchedFlags;
    public int correctGuesses;
    public int totalGuesses;
    public float timer;
}
