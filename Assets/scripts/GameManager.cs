using System.Collections;
using System.Xml.Serialization;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Mathematics;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool isGameStarted;
    public GameObject platformSpwaner;

    [Header("GameOver")]
    public GameObject GameOverPanel;
    public GameObject NewHighScoreImage;

    public Text LastScoreText;
    

    [Header("Score")]
    public Text ScoreText;
    public Text BestText;
    public Text RubyText;
    public Text StarText; 

    int Score = 0;
    int BestScore ,TotalStar ,TotalRuby;
    bool CountScore;

    [Header("For Player")]
    public GameObject[] Player;
    Vector3 PlayerStartPos =new Vector3(0, 2, 0);
    int SelectedCar =0;

    [Header("For Music")]
    public AudioSource aSource;
    public AudioClip bgMusic;

    private void Awake()
    {
        if(instance==null)
        {
            instance =this;
        }
           //Get Selcted Car
        SelectedCar =PlayerPrefs.GetInt("SelectCar");
        Instantiate(Player[SelectedCar] ,PlayerStartPos ,quaternion.identity);
    }//Awake
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aSource.clip = bgMusic;
        aSource.Play();
     
         //TotalDiamond
        TotalRuby =PlayerPrefs.GetInt("TotalRuby");
        RubyText.text = TotalRuby.ToString();
        //TotalStar
        TotalStar=PlayerPrefs.GetInt("TotalStar");
        StarText.text = TotalStar.ToString();
       //BEstScore
       BestScore = PlayerPrefs.GetInt("BestScore"); 
       BestText.text = BestScore.ToString();
    }//Start

    // Update is called once per frame
    void Update()
    {
        if(!isGameStarted)
        {
            if(Input.GetMouseButtonDown(0))
            {
                GameStart();
            }
        }
    }//Update

    public void GameStart()
    {
        isGameStarted = true;
        CountScore = true;
        StartCoroutine(UpdateScore());
        platformSpwaner.SetActive(true);
    }

    public void GameOver()
    {
        aSource.Stop();
        GameOverPanel.SetActive(true);
        LastScoreText.text = Score.ToString();
        CountScore = false;
        platformSpwaner.SetActive(false);
        if(Score>BestScore)
        {
            PlayerPrefs.SetInt("BestScore",Score); 
            NewHighScoreImage.SetActive(true);
        }
    }//GameOver

    IEnumerator UpdateScore()
    {
        while(CountScore)
        {
            yield return new WaitForSeconds(1f);
            Score++;
            if(Score>BestScore)
            {
                ScoreText.text = Score.ToString("D5");
                BestText.text = Score.ToString();
            }
           
                 ScoreText.text = Score.ToString("D5");
            
        }
    }//UpdateScore

    public void ReplayGame()
    {
        SceneManager.LoadScene("Level");
    }//ReplayGame
     public void HomeGame()
    {
        SceneManager.LoadScene("ChooseCar");
    }//Home

    
public void GetStar()
    {
        SoundManager.sm.StarSound();
        int NewStar = TotalStar++;
        PlayerPrefs.SetInt("TotalStar",NewStar);
        StarText.text = TotalStar.ToString();
    }//get star

     public void GetRuby()
    {
        SoundManager.sm.RubySound();
        int NewRuby = TotalRuby++;
        PlayerPrefs.SetInt("TotalRuby",NewRuby);
        RubyText.text = TotalRuby.ToString();
    }//get ruby
}
