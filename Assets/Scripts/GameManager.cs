using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public enum GameStage { Play, Pause, Win, Lose }

// Runs before other scripts so Instance is ready when balls register in OnEnable.
[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static GameStage CurrentStage { get; private set; } = GameStage.Play;

    /// <summary>Fired once per stage change (Play, Pause, Win, Lose).</summary>
    public static event Action<GameStage> OnStageChanged;

    [FormerlySerializedAs("newCounter")]
    [SerializeField] private Counter counter;

    [Tooltip("Seconds after the first ball reaches the cup before the level is resolved.")]
    [FormerlySerializedAs("time")]
    [SerializeField] private float timeout = 7f;

    [Tooltip("Used instead of 'timeout' once enough balls exist to fill the cup.")]
    [SerializeField] private float timeoutWhenAllSpawned = 7f;

    private readonly HashSet<GameObject> balls = new HashSet<GameObject>();
    private float timer;
    private bool allBallsSpawned;

    public int BallCount => balls.Count;

#if UNITY_EDITOR
    // Keeps statics clean when "Enter Play Mode Options" (no domain reload) is enabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        OnStageChanged = null;
        CurrentStage = GameStage.Play;
        Instance = null;
    }
#endif

    private void Awake()
    {
        Instance = this;
        CurrentStage = GameStage.Play; // set directly, no event: this is a fresh level
        Time.timeScale = 1f;
        timer = 0f;
        allBallsSpawned = false;

        if (counter == null)
            Debug.LogError("GameManager: Counter reference is missing.", this);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void RegisterBall(GameObject ball) => balls.Add(ball);

    public void UnregisterBall(GameObject ball) => balls.Remove(ball);

    public void Pause()
    {
        if (CurrentStage != GameStage.Play) return;
        Time.timeScale = 0f;
        SetStage(GameStage.Pause);
    }

    public void Resume()
    {
        if (CurrentStage != GameStage.Pause) return;
        Time.timeScale = 1f;
        SetStage(GameStage.Play);
    }

    private void Update()
    {
        // Win/Lose is decided once. After that (or while paused) nothing runs.
        if (CurrentStage != GameStage.Play) return;
        if (counter == null || !counter.HasFirstBall) return;

        if (!allBallsSpawned && BallCount >= counter.MaxCount)
            allBallsSpawned = true;

        timer += Time.deltaTime;

        float limit = allBallsSpawned ? timeoutWhenAllSpawned : timeout;
        if (timer < limit) return;

        SetStage(counter.Count >= counter.MaxCount ? GameStage.Win : GameStage.Lose);
    }

    private void SetStage(GameStage stage)
    {
        if (CurrentStage == stage) return;
        CurrentStage = stage;
        OnStageChanged?.Invoke(stage);
    }
}
