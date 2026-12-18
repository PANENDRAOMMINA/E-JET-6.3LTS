using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class scorecounter : MonoBehaviour
{
    // Start is called before the first frame update
    public static scorecounter instance;
    private float score;
    public Text scoretext;
    public Text highscore;

    private float bestScore;
     void Awake()
    {
        if(instance==null)
        {
            instance = this;
        }
       
    }
    void Start()
    {
        bestScore = PlayerPrefs.GetFloat("highscore", 0);
        highscore.text = bestScore.ToString();
    }

    void OnEnable()
    {
        // start listening to GameEvents.PlayerCrashed
        GameEvents.PlayerCrashed += SaveHighScore;
    }

    void OnDisable()
    {
        // stop listening
        GameEvents.PlayerCrashed -= SaveHighScore;
        SaveHighScore();                            
    }

    void SaveHighScore()
    {
        // if score is bigger than bestScore:
        //   bestScore becomes score
        //   save it with PlayerPrefs.SetFloat
        //   call PlayerPrefs.Save()
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetFloat("highscore", bestScore);
            PlayerPrefs.Save();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (spawner.instance.stopspawning == false)
        {
            score += Time.deltaTime;
            score = Mathf.Round(score * 100f) / 100f;
            scoretext.text = score.ToString();
            
        }
    }
     
}
