using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    public static float TimePoint;
    GameObject point;
    GameObject LifeBar;
    // Start is called before the first frame update
 
    void Start()
    {
        this.LifeBar = GameObject.Find("LifeBar");
        this.point = GameObject.Find("Score");
    }
    public void Backgroundsound()
    {
        GameObject.Find("BackgroundSound").GetComponent<AudioSource>().Play();
    }
    public void DecreaseHp()
    {
        this.LifeBar.GetComponent<Image>().fillAmount -= 0.2f;
        GetComponent<AudioSource>().Play();
    }
    public void IncreaseHp()
    {
        this.LifeBar.GetComponent<Image>().fillAmount += 0.2f;
        GameObject.Find("LifeSound").GetComponent<AudioSource>().Play();
    }
    // Update is called once per frame
    void Update()
    {
        TimePoint += Time.deltaTime * 5;
        this.point.GetComponent<Text>().text = "score:" + TimePoint.ToString("F0");
        if (this.LifeBar.GetComponent<Image>().fillAmount <= 0.1)
        {
            SceneManager.LoadScene("GameOverScene");
            
        }
    }
}
