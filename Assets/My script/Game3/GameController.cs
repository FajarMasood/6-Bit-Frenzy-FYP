using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Linq; // For Shuffle (optional, but recommended)

public class GameController : MonoBehaviour
{
    [SerializeField]
    private Sprite backImage;

    public Sprite[] puzzles;
    Sound sound;

    public List<Sprite> gamePuzzles = new List<Sprite>();

    public List<Button> btns = new List<Button>();

    private bool firstGuess, secondGuess;

    private int coundGuesses;
    private int countCorrectGuesses;
    private int gameGuesses;
    private int firstGuessIndex = -1; // Initialize to -1 to indicate no guess yet
    private int secondGuessIndex = -1; // Initialize to -1 to indicate no second guess yet

    private string firstGuessPuzzle, secondGuessPuzzle;
     public GameObject winmenu;
      private void Awake()
      {
        sound=GameObject.FindGameObjectWithTag("audiogame3").GetComponent<Sound>();
      }


      public void InitializeAndStartGame()
{
    GetButtons(); // This will now get the buttons that have been created
    if (btns.Count == 0)
    {
        Debug.LogError("No buttons found after creation. Check your tags and prefabs.");
        return;
    }
    InitializeGame();
    AddListeners();
    gameGuesses = gamePuzzles.Count / 2;
}

    void Start()
    {
        GetButtons();
        AddListeners();
        Shuffle(gamePuzzles);
        InitializeGame();
        gameGuesses=gamePuzzles.Count/2;
    }

    void InitializeGame()
    {
        AddGamePuzzles();
        Shuffle(gamePuzzles); // Randomize the puzzle order
        AssignPuzzlesToButtons();
        gameGuesses = gamePuzzles.Count / 2;
        ResetGuesses();
    }

    void ResetGuesses()
    {
        firstGuess = false;
        secondGuess = false;
        firstGuessIndex = -1;
        secondGuessIndex = -1;
        firstGuessPuzzle = null;
        secondGuessPuzzle = null;
    }

    void GetButtons()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("PuzzleButton");
        btns = objects.Select(obj => obj.GetComponent<Button>()).ToList();

        foreach (Button btn in btns)
        {
            btn.image.sprite = backImage;
            btn.interactable = true;
            btn.image.color = Color.white; // Reset color if the game restarts
        }
    }

    void AddGamePuzzles()
    {
        gamePuzzles.Clear(); // Clear previous puzzles if the game restarts
        int numButtons = btns.Count;
        int numPairs = numButtons / 2;

        if (puzzles.Length < numPairs)
        {
            Debug.LogError("Not enough unique puzzles to create pairs for all buttons.");
            return;
        }

        List<Sprite> selectedPuzzles = puzzles.Take(numPairs).ToList();

        foreach (Sprite puzzle in selectedPuzzles)
        {
            gamePuzzles.Add(puzzle);
            gamePuzzles.Add(puzzle);
        }

        if (numButtons % 2 != 0)
        {
            Debug.LogWarning("Uneven number of buttons. One button will not have a pair.");
        }
    }

    void AssignPuzzlesToButtons()
    {
        if (gamePuzzles.Count != btns.Count)
        {
            //Debug.LogError("Number of puzzles does not match the number of buttons.");
            return;
        }

        for (int i = 0; i < btns.Count; i++)
        {
            // No need to set the sprite here initially, it's set on click
        }
    }

    // Fisher-Yates shuffle algorithm
    void Shuffle<T>(List<T> list)
    {
        System.Random random = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }

    void AddListeners()
    {
        foreach (Button btn in btns)
        {
            btn.onClick.RemoveAllListeners(); // Prevent duplicate listeners if the game restarts
            btn.onClick.AddListener(() => PickAPuzzle(btn));
        }
    }

    public void PickAPuzzle(Button clickedButton)
    {
        if (firstGuess && secondGuess) return; // Prevent picking if two guesses are already made

        int buttonIndex = btns.IndexOf(clickedButton);

        if (buttonIndex == -1)
        {
            Debug.LogError("Clicked button not found in the btns list.");
            return;
        }

        if (clickedButton.image.sprite != backImage) return; // Prevent clicking already revealed buttons
        sound.PlaySFX(sound.BTN);

        if (!firstGuess)
        {
            firstGuess = true;
            firstGuessIndex = buttonIndex;
            firstGuessPuzzle = gamePuzzles[firstGuessIndex].name;
            btns[firstGuessIndex].image.sprite = gamePuzzles[firstGuessIndex];
        }
        else if (!secondGuess)
        {
            secondGuess = true;
            secondGuessIndex = buttonIndex;

            if (secondGuessIndex == firstGuessIndex) // Prevent picking the same button twice
            {
                secondGuess = false;
                return;
            }

            secondGuessPuzzle = gamePuzzles[secondGuessIndex].name;
            btns[secondGuessIndex].image.sprite = gamePuzzles[secondGuessIndex];

            coundGuesses++;
            StartCoroutine(CheckIfThePuzzlesMatch());
        }
    }

    IEnumerator CheckIfThePuzzlesMatch()
    {
        yield return new WaitForSeconds(1f);

        if (firstGuessPuzzle == secondGuessPuzzle)
        

        {
            sound.PlaySFX(sound.Correct);
            yield return new WaitForSeconds(0.5f);
            btns[firstGuessIndex].interactable = false;
            btns[secondGuessIndex].interactable = false;

            btns[firstGuessIndex].image.color = new Color(0, 0, 0, 0);
            btns[secondGuessIndex].image.color = new Color(0, 0, 0, 0);

            countCorrectGuesses++;
            CheckIfGameIsFinished();
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
            btns[firstGuessIndex].image.sprite = backImage;
            btns[secondGuessIndex].image.sprite = backImage;
        }

        yield return new WaitForSeconds(0.5f);
        ResetGuesses();
    }

    void CheckIfGameIsFinished()
    {
        if (countCorrectGuesses == gameGuesses)
        {
            winmenu.SetActive(true);
            Debug.Log("Game Finished! Total Guesses: " + coundGuesses);
            // You can add UI feedback or trigger other game events here.
        }
    }

    // Optional: Method to restart the game
    public void RestartGame()
    {
        countCorrectGuesses = 0;
        coundGuesses = 0;
        GetButtons(); // Re-fetch buttons in case the layout changed
        InitializeGame();
    }

   
}