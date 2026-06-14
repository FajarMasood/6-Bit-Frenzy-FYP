using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControl : MonoBehaviour
{
    public float speed;

    public GameObject laser;
    public GameObject LeftLaser;
    public GameObject RightLaser;
    public GameObject ExplosionGo;
    public GameObject gameOverPanel;

    public Text LivesText;
    const int MaxLives = 3;
    int lives;

    private Vector3 startPosition;

    public void Init()
    {
        lives = MaxLives;
        LivesText.text = lives.ToString();
        gameObject.SetActive(true);
    }

    void Awake()
    {
        startPosition = transform.position;
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        if(Input.GetKeyDown("space"))
        {
            GetComponent<AudioSource>().Play();

            GameObject laser1 = (GameObject)Instantiate (laser);
            laser1.transform.position = LeftLaser.transform.position;

            GameObject laser2 = (GameObject)Instantiate (laser);
            laser2.transform.position = RightLaser.transform.position;
        }

        float x = Input.GetAxisRaw ("Horizontal");
        float y =  Input.GetAxisRaw ("Vertical");

        Vector2 direction = new Vector2(x,y).normalized;

        Move(direction);
    }

    void Move(Vector2 direction)
    {
        Vector2 min = Camera.main.ViewportToWorldPoint( new Vector2(0,0));
        Vector2 max = Camera.main.ViewportToWorldPoint( new Vector2(1,1));

        max.x = max.x - 0.225f;
        min.x = min.x + 0.225f;

        max.y = max.y - 0.285f;
        min.y = min.y + 0.285f;

        Vector2 pos = transform.position;
        pos += direction * speed * Time.deltaTime;

        pos.x = Mathf.Clamp (pos.x, min.x , max.x);
        pos.y = Mathf.Clamp (pos.y, min.y , max.y);

        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if((col.tag == "Enemyship") || (col.tag == "EnemyLaser"))
        {
            PlayExplosion();

            lives--;
            LivesText.text = lives.ToString();

            if(lives <= 0)
            {
                Destroy(gameObject);
                 gameOverPanel.SetActive(true);
                Invoke("ReloadCurrentScene", 2f);
                StopAllCoroutines();
            }
            else
            {
                RespawnPlayer();
            }
        }
    }

    void PlayExplosion()
    {
        GameObject explosion = (GameObject)Instantiate(ExplosionGo);
        explosion.transform.position = transform.position;
    }

    void RespawnPlayer()
    {
        transform.position = startPosition;
        gameObject.SetActive(true);
    }

    void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}