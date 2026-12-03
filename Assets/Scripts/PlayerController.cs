using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    public float ThrustForce = 1.7f;
    public float MaxSpeed = 9.5f;
    public GameObject boosterFlame;

    public float spawnRangeX = 5f;
    public float spawnRangeY = 3.5f;
    public float minSpawnDistance = 2f;

    Rigidbody2D rb;

    private Button restartButton;
    private Button shopButton;
    private VisualElement shopScreen;

    public UIDocument uiDocument;

    public GameObject collectable;

    private Label scoreText;

    private float elapsedTime = 0f;
    public int score = 0;
    public float scoreMult = 10f;

    public GameObject explosionEffect;

    public ParticleSystem speedParticles;

    public static bool isGameStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        score = PlayerPrefs.GetInt("SavedScore", 0);
        rb = GetComponent<Rigidbody2D>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        shopButton = uiDocument.rootVisualElement.Q<Button>("ShopButton");
        shopScreen = uiDocument.rootVisualElement.Q<VisualElement>("ShopScreen");

        scoreText.text = ": " + score;

        Label shopTitle = shopScreen.Q<Label>();
        shopTitle.text = "Shop";
        shopTitle.style.color = Color.white;
        shopScreen.style.display = DisplayStyle.None;

        shopButton.BringToFront();
        restartButton.clicked += ReloadScene;
        shopButton.clicked += ToggleShop;


        if (!isGameStarted)
        {
            Destroy(gameObject);
            restartButton.text = "Start";
        }else
        {
            restartButton.text = "Restart";
            restartButton.style.display = DisplayStyle.None;
            shopButton.style.display = DisplayStyle.None;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        elapsedTime += Time.deltaTime;
        scoreText.text = ": " + score;
        //Debug.Log("score: "+ score);

        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Debug.Log("Mouse Position: " + mousePos);
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;
            rb.AddForce(direction * ThrustForce);

            if (rb.linearVelocity.magnitude > MaxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * MaxSpeed;
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                boosterFlame.SetActive(true);
                //if (rb.linearVelocity.magnitude >= MaxSpeed / 1.5){
                    speedParticles.Play();
                //} else
            //{
            //   speedParticles.SetActive(false);
            //}
            }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                boosterFlame.SetActive(false);
                speedParticles.Stop();
            }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectable"))
        {
            Destroy(other.gameObject);
            score++;
            float randomX = Random.Range(-spawnRangeX, spawnRangeX);
            float randomY = Random.Range(-spawnRangeY, spawnRangeY);
            Instantiate(collectable, new Vector3(randomX, randomY, 0), Quaternion.identity);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        SaveScore();
        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
        scoreText.text = ": " + score;
        shopButton.style.display = DisplayStyle.Flex;
    }

    public void SaveScore()
    {
        PlayerPrefs.SetInt("SavedScore", score);
        PlayerPrefs.Save(); 
    }

    void OnApplicationQuit()
    {
        SaveScore();
    }

    void ReloadScene()
    {
        isGameStarted = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ToggleShop()
    {
        if (shopScreen.style.display.value == DisplayStyle.None)
        {
            shopScreen.style.display = DisplayStyle.Flex;
            restartButton.style.display = DisplayStyle.None;
            shopButton.text = "Back";
        }else
        {
            shopScreen.style.display = DisplayStyle.None;
            restartButton.style.display = DisplayStyle.Flex;
            shopButton.text = "Shop";
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticState()
    {
        isGameStarted = false;
    }
}
