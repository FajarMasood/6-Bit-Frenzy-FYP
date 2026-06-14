using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TilesScript : MonoBehaviour
{
    public Vector3 targetPosition;
    private Vector3 correctPosition;
    private SpriteRenderer _sprite;
    public int number;

    private Vector3 lastTarget;
    private bool isCorrect = true; // shuru me tile correct hai

    public static List<TilesScript> allTiles = new List<TilesScript>(); // sari tiles ka record
    private static bool hasWon = false; // win sirf ek dafa show ho

    [Header("UI References")]
    public GameObject winPanel; // ✅ Inspector me assign karo (sirf ek tile pe assign karna zaroori hai)

    void Awake()
    {
        targetPosition = transform.position;
        correctPosition = transform.position;
        _sprite = GetComponent<SpriteRenderer>();
        lastTarget = targetPosition;

        // apni tile ko list me add karo
        allTiles.Add(this);
    }

    void Update()
    {
        // Smooth move
        transform.position = Vector3.Lerp(transform.position, targetPosition, 0.09f);

        // Agar tile correct jagah pe hai
        if (targetPosition == correctPosition)
        {
            _sprite.color = Color.green;

            // ✅ Sirf us waqt sound play kare jab pehle wrong tha aur ab sahi hua
            if (!isCorrect)
            {
                Sound.Instance.PlaySFX(Sound.Instance.Correct);
                isCorrect = true;

                // Jab tile sahi hua, tab win check karo
                CheckAllTilesCorrect();
            }
        }
        else
        {
            _sprite.color = Color.white;
            isCorrect = false;
        }

        // 🔊 Play button sound jab target change ho
        if (targetPosition != lastTarget)
        {
            Sound.Instance.PlaySFX(Sound.Instance.BTN);
            lastTarget = targetPosition;
        }
    }

    // ✅ Ye method har tile se win check karega
    void CheckAllTilesCorrect()
    {
        if (hasWon) return; // agar already win ho gaya to skip

        foreach (TilesScript tile in allTiles)
        {
            if (tile.targetPosition != tile.correctPosition)
            {
                return; // koi tile abhi tak sahi nahi hai
            }
        }

        // Agar yahan tak agaye → sab sahi ho gaye ✅
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        hasWon = true;

        // Optional: ek win sound play kar do
        Sound.Instance.PlaySFX(Sound.Instance.Correct);
    }
}
