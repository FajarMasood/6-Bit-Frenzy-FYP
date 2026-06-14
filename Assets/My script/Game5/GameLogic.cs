using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
    [SerializeField] private Transform EmptySpace;
    private Camera _camera;
    [SerializeField] private TilesScript[] tiles;
    private int EmptySpaceIndex;

    // Start is called before the first frame update
    void Start()
    {
        _camera = Camera.main;
         EmptySpaceIndex = tiles.Length - 1;
        Shuffle();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
            if(hit)
            {
               if (Vector2.Distance(EmptySpace.position, hit.transform.position) < 4)
               {
                    Vector2 latestEmptySpacePosition = EmptySpace.position;
                    TilesScript thisTile = hit.transform.GetComponent<TilesScript>();
                    EmptySpace.position = thisTile.targetPosition;
                    thisTile.targetPosition = latestEmptySpacePosition;

                    int tileIndex = findIndex(thisTile);
                    tiles[EmptySpaceIndex] = tiles[tileIndex];
                    tiles[tileIndex] = null;
                    EmptySpaceIndex = tileIndex;
               }
            }
        }
    }

     public void Shuffle()
    {
        if(EmptySpaceIndex != 15)
        {

            var tilesOn15LastPos = tiles[15].targetPosition;
            tiles[15].targetPosition = EmptySpace.position;
            EmptySpace.position = tilesOn15LastPos;
            tiles[EmptySpaceIndex] = tiles[15];
            tiles[15] = null;
            EmptySpaceIndex = 15;
        }


        int invertion;
        do
        {


            for (int i=0; i <= 14; i++)
            {
                var lastPos = tiles[i].targetPosition;
                int randomIndex = Random.Range(0, 14);
                tiles[i].targetPosition = tiles[randomIndex].targetPosition;
                tiles[randomIndex].targetPosition = lastPos;

                var tile = tiles[i];
                tiles[i] = tiles[randomIndex];
                tiles[randomIndex] = tile;
            }

            invertion = GetInversion();
            Debug.Log("Puzzle is shuffled");
        } while(invertion % 2 !=0);

    }

    public int findIndex(TilesScript ts)
    {
        for(int i=0; i < tiles.Length; i++)
        {
            if (tiles[i] !=null)
            {
                if(tiles[i] == ts)
                {
                    return i;
                }
            }
        }
        return -1;
    }

    int GetInversion()
    {
        int inversionsSum = 0;
        for (int i=0; i < tiles.Length; i++)
        {
            int thisTileInvertion = 0;
            for (int j = i; j < tiles.Length; j++)
            {
                if(tiles[j] != null)
                {
                    if(tiles[i].number > tiles[j].number)
                    {
                        thisTileInvertion++;
                    }
                }
            }
            inversionsSum += thisTileInvertion;
        }
        return inversionsSum;
    }
}