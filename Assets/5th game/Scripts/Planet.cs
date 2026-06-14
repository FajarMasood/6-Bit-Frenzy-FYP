using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planet : MonoBehaviour
{
    public float speed;
    public bool isMoving;

    private Vector2 screenMinWorld;
    private Vector2 screenMaxWorld;
    private float planetHalfHeight;

    void Awake()
    {
        isMoving = false;

        screenMinWorld = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        screenMaxWorld = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            planetHalfHeight = spriteRenderer.sprite.bounds.extents.y;
        }
    }

    void Update()
    {
        if (!isMoving)
            return;

        Vector2 position = transform.position;

        position = new Vector2(position.x, position.y + speed * Time.deltaTime);

        transform.position = position;

        if (transform.position.y + planetHalfHeight < screenMinWorld.y)
        {
            isMoving = false;
        }
    }

    public void ResetPosition()
    {
        float randomX = Random.Range(screenMinWorld.x, screenMaxWorld.x);
        float spawnY = screenMaxWorld.y + planetHalfHeight;

        transform.position = new Vector2(randomX, spawnY);
    }
}