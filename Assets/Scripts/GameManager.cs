using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameStage {  Play,Pause,Win,Lose}

public class GameManager : MonoBehaviour
{
    public static GameStage gameStage;
    public Counter newCounter;
    public float time;
    public float timer;

    public GameObject[] ball;
    public int ballCount;
    public List<GameObject> ballList = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        gameStage = GameStage.Play;
        timer = 0;
    }



    public int ballSayi()
    {
        return ballList.Count;
    }


    // Update is called once per frame
    void Update()
    {
        ballCount =ballSayi();

        ball = GameObject.FindGameObjectsWithTag("Ball");

        if (newCounter.firsCountTrigger)
        {
            ballCount = ballSayi();

            if (newCounter.maxCounnt <= ballSayi() + 1)
            {
                time = 7;
            }
        }

        if (newCounter.firsCountTrigger)
        {
            timer += Time.deltaTime;
            if(timer >= time)
            {
                if (newCounter.maxCounnt <= newCounter.Count)
                {
                    gameStage = GameStage.Win;
                    Debug.Log(gameStage);
                }
                else
                {
                    gameStage = GameStage.Lose;
                    Debug.Log(gameStage);
                }
            }
            


        }

    }
}
