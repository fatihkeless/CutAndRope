using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject canvasRuntime;
    public GameObject canvasFail;
    public GameObject canvasWin;

    private void Start()
    {
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        if(GameManager.gameStage == GameStage.Win)
        {
            canvasRuntime.SetActive(false);
            canvasWin.SetActive(true);
        }

        if (GameManager.gameStage == GameStage.Lose)
        {
            canvasRuntime.SetActive(false);
            canvasFail.SetActive(true);
        }

        Debug.Log(Camera.main.ScreenToWorldPoint(Input.mousePosition));

    }

    public void ReStart()
    {

        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);

    }

    public void NextLevel()
    {

        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);

    }




}
