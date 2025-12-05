using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;
using JetBrains.Annotations;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Transform[] spawnPoints;
    public GameObject duckPrefab;
    public SpriteRenderer bg;
    public Color blueColor;

    public GameObject dogMiss, dogHit;
    public SpriteRenderer dogSprite;
    public Sprite[] victorySprites;
    public AudioClip laughSound;
    public AudioClip quackSound;
    public AudioClip caughtSound;

    public TextMeshProUGUI roundText;
    int roundNumber = 1;
    int totalTrials = 10;

    public int totalHits;
    int ducksCreated;
    bool isRoundOver;

    public TextMeshProUGUI scoreText, hitsText;
    int score, hits, totalClicks;

    // Awake runs before any Start methods — assign instance early so ducks can call into GameManager safely
    void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
            Destroy(gameObject);

        UpdateUI();
    }

    // Start is kept but empty because initialization moved to Awake
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
        else
            Debug.LogWarning("GameManager.scoreText is not assigned in the inspector.");

        if (hitsText != null)
            hitsText.text = $"Hits: {hits}";
        else
            Debug.LogWarning("GameManager.hitsText is not assigned in the inspector.");

        if (roundText != null)
            roundText.text = $"Round: {roundNumber}";
    }

    public void CallCreateDucks()
    {
        StartCoroutine(CreateDucks(2));
    }

    IEnumerator CreateDucks(int _count)
    {
        yield return new WaitForSeconds(1);

        // track how many ducks we spawn this round
        ducksCreated = _count;

        for (int i = 0; i < _count; i++)
        {
            GameObject _duck = Instantiate(duckPrefab, spawnPoints[Random.Range(0, spawnPoints.Length)].position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(quackSound, Camera.main.transform.position);
        }

        // start the round timer that will force ducks to fly away after time runs out
        StartCoroutine(TimeUp());
    }

    IEnumerator TimeUp()
    {
        yield return new WaitForSeconds(10f);

        // affect all ducks currently in the scene
        DuckScript[] ducks = FindObjectsOfType<DuckScript>();
        for (int i = 0; i < ducks.Length; i++)
        {
            ducks[i].Timeup();
        }

        bg.color = Color.red;
        yield return new WaitForSeconds(0.25f);
        bg.color = blueColor;

        // Round should end after timeup as well
        if (!isRoundOver)
            StartCoroutine(RoundOver());
    }

    IEnumerator RoundOver()
    {
        isRoundOver = true;
        yield return new WaitForSeconds(1f);

        if (ducksCreated <= 0)
        {
            dogHit.SetActive(true);
            dogSprite.sprite = victorySprites[0];
            AudioSource.PlayClipAtPoint(caughtSound, Camera.main.transform.position);
        }
        else if (ducksCreated == 1)
        {
            dogHit.SetActive(true);
            dogSprite.sprite = victorySprites[1];
            AudioSource.PlayClipAtPoint(caughtSound, Camera.main.transform.position);
        }
        else
        {
            dogMiss.SetActive(true);
            AudioSource.PlayClipAtPoint(laughSound, Camera.main.transform.position);
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene(0);
        }

        yield return new WaitForSeconds(2f);
        dogHit.SetActive(false);
        dogMiss.SetActive(false);
        CallCreateDucks();

        isRoundOver = false;
    }

    public void HitDuck()
    {
        StartCoroutine(Hit());
    }

    IEnumerator Hit()
    {
        totalHits++;
        score += 10;
        hits++;
        bg.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        bg.color = blueColor;

        // update UI immediately when score/hits change
        UpdateUI();

        ducksCreated--;

        if (ducksCreated == 0)
        {
            if (!isRoundOver)
            {
                StartCoroutine(RoundOver());
            }
        }
    }
}
