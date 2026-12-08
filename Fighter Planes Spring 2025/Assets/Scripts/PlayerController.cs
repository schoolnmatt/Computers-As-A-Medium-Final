using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    public int lives;
    private float speed;
    private bool invincible = false;
    private bool hasShield = false;
    private bool hasBoost = false;
    private GameManager gameManager;
    private float horizontalInput;
    private float verticalInput;

    public GameObject bulletPrefab;
    public GameObject explosionPrefab;
    public GameObject thrusterPrefab;
    public GameObject shieldPrefab;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        lives = 3;
        speed = 10.0f;
        shieldPrefab.SetActive(false);
        gameManager.score = 0;
        gameManager.ChangeLivesText(lives);
        gameManager.ChangeScoreText(gameManager.score);
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Shooting();
    }

    public void LoseALife()
    {
        //lives = lives - 1;
        //lives -= 1;
        if (invincible)
        {
            return;
        }
        if (hasShield == true)
        {
            hasShield = false;
            shieldPrefab.SetActive(false);
            gameManager.ManagePowerupText(0);
            gameManager.PlaySound(2);
            return;
        }
        lives--;
        gameManager.ChangeLivesText(lives);
        invincible = true;
        StartCoroutine(InvincibleOff());
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.4f);
        if (lives == 0)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.PlaySound(3);
            Destroy(this.gameObject);
            SceneManager.LoadScene("Lose Screen");
        }
    }

    IEnumerator InvincibleOff()
    {
        yield return new WaitForSeconds(2f);
        invincible = false;
        GetComponent<SpriteRenderer>().color = Color.white;
        gameManager.PlaySound(2);
    }
    IEnumerator SpeedPowerDown()
    {
        yield return new WaitForSeconds(3f);
        speed = 10f;
        hasBoost = false;
        thrusterPrefab.SetActive(false);
        gameManager.ManagePowerupText(0);
        gameManager.PlaySound(2);
    }
    IEnumerator DashEnd()
    {
        yield return new WaitForSeconds(.1f);
        if (!hasBoost)
            speed = 10f;
    }

    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Powerup")
        {
            Destroy(whatDidIHit.gameObject);
            int whichPowerup = Random.Range(1, 3);
            gameManager.PlaySound(1);
            switch (whichPowerup)
            {
                case 1:
                    //Picked up speed
                    hasBoost = true;
                    speed = 20f;
                    StartCoroutine(SpeedPowerDown());
                    thrusterPrefab.SetActive(true);
                    gameManager.ManagePowerupText(1);
                    break;
                case 2:
                    //Picked up shield
                    if (hasShield == false)
                    {
                        hasShield = true;
                        shieldPrefab.SetActive(true);
                    }
                    gameManager.ManagePowerupText(4);
                    break;
            }
        }
        else if (whatDidIHit.tag == "EnemyWeapons")
        {
            LoseALife();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.PlaySound(3);
            Destroy(whatDidIHit.gameObject);
        }
    }

    void Shooting()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
            gameManager.PlaySound(5);
        }
    }

    void Movement()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * speed);

        float horizontalScreenSize = gameManager.horizontalScreenSize;
        float verticalScreenSize = gameManager.verticalScreenSize;

        if (Input.GetKeyDown(KeyCode.LeftShift) && hasBoost != true)
        {
            speed = 30f;
            StartCoroutine(DashEnd());
        }

        if (transform.position.x <= -horizontalScreenSize || transform.position.x > horizontalScreenSize)
        {
            transform.position = new Vector3(transform.position.x * -1, transform.position.y, 0);
        }

        if (transform.position.y <= -verticalScreenSize || transform.position.y > verticalScreenSize)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y * -1, 0);
        }

    }
}
