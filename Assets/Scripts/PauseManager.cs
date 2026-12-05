using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject canvasRuntime;
    [SerializeField] private GameObject canvasFail;
    [SerializeField] private GameObject canvasWin;

    [Tooltip("Scene loaded after the last level (e.g. main menu or first level).")]
    [SerializeField] private int fallbackSceneIndex = 0;

    private void Start()
    {
        Application.targetFrameRate = 60;
    }

    private void OnEnable()
    {
        GameManager.OnStageChanged += HandleStageChanged;
    }

    private void OnDisable()
    {
        GameManager.OnStageChanged -= HandleStageChanged;
    }

    private void HandleStageChanged(GameStage stage)
    {
        switch (stage)
        {
            case GameStage.Win:
                SetCanvases(runtime: false, win: true, fail: false);
                break;
            case GameStage.Lose:
                SetCanvases(runtime: false, win: false, fail: true);
                break;
        }
    }

    private void SetCanvases(bool runtime, bool win, bool fail)
    {
        if (canvasRuntime != null) canvasRuntime.SetActive(runtime);
        if (canvasWin != null) canvasWin.SetActive(win);
        if (canvasFail != null) canvasFail.SetActive(fail);
    }

    public void ReStart()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings)
            next = fallbackSceneIndex;

        SceneManager.LoadSceneAsync(next);
    }
}
