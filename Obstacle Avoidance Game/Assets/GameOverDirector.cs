using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameOverDirector : MonoBehaviour
{
    Text BestScore;
    //GameObject Score;
    // Start is called before the first frame update
    
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        this.BestScore = GameObject.Find("BestRecord").GetComponent<Text>();
        //this.Score = GameObject.Find("Score");
        float bestscore = PlayerPrefs.GetFloat("Bestscore");
        if (bestscore < GameDirector.TimePoint)
        {
            bestscore = GameDirector.TimePoint;
            PlayerPrefs.SetFloat("Bestscore", bestscore);
        }
        BestScore.text = "Best score:" + (int)bestscore; 
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene("GameScene");
            GameDirector.TimePoint = 0;
        }

    }
}
