using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ObjectManager : MonoBehaviour
{
    public List<GameObject> targets;
    public bool isGameActive;
    public TextMeshProUGUI scoreeText;
    public TextMeshProUGUI gameOverText;
    public GameObject titleScreen;
    public Button restartGame;
    public int score;
    public float repeatTime = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void UpdateScore(int socreToAdd)
    {
        score += socreToAdd;
        scoreeText.text = "Score :" + score;

    }



    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        isGameActive = false;
        restartGame.gameObject.SetActive(true);
    }


    IEnumerator SpawnRandom()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(repeatTime);
            int index = Random.Range(0, targets.Count);
            Instantiate(targets[index]);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartGame(int difficulty)
    {
        titleScreen.gameObject.SetActive(false);
        isGameActive = true;
        score = 0;
        repeatTime /= difficulty;
        UpdateScore(0);
        StartCoroutine(SpawnRandom());
    }

}
