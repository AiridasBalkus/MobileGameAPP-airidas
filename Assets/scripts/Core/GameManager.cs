using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum State { Playing, Paused, Won, Lost }
    public State Current { get; private set; } = State.Playing;
    public event Action<State> StateChanged;
    public static int LastScore { get; private set; }
    public static int HighScore => PlayerPrefs.GetInt("highscore", 0);

    const int LevelId = 1;
    static int s_attempt;
    float _startTime;
    int _coinsEarned;

    [SerializeField] LaneRunner runner;
    [SerializeField] float resultDelay = 1f; // seconds to wait before going to result scene
    [SerializeField] float finishDistance = 1200f;
    [SerializeField] int pickupValue = 10;
    [SerializeField] int coinsPerPickup = 5;
    int _bonus;
    public int Distance => Mathf.Max(0, Mathf.FloorToInt(runner.transform.position.z - _startZ));
    public int Score => Distance + _bonus;

    public static bool LastRunWon { get; private set; }
    public static bool LastRunNewBest { get; private set; }
    float _startZ;

    // Endless after the finish line: passing finishDistance marks the run as finished,
    // the run keeps going, and the death that follows ends it as Won.
    public bool Finished { get; private set; }
    public event Action FinishReached;

    // ResumeGuard state for the result delay
    CancellationTokenSource _resultCts;
    bool _paused;         // last value seen from LifecycleGuard
    bool _resultPending;  // run ended, Result not loaded yet
    bool _resultDone;     // Result load requested: never again
    float _endTime;       // scaled Time.time at EndRun (freezes while timeScale is 0)

    void OnEnable() => LifecycleGuard.PausedChanged += OnPausedChanged;
    void OnDisable()
    {
        LifecycleGuard.PausedChanged -= OnPausedChanged;
        if (_resultCts != null) { _resultCts.Cancel(); _resultCts.Dispose(); _resultCts = null; }
    }
    void Start()
    {
        _startZ = runner.transform.position.z;
        SetState(State.Playing);
        _startTime = Time.time;
        s_attempt++;
        var audio = AudioService.Instance;
        if (audio) audio.RunStart();
        Telemetry.Log("level_start", ("level_id", LevelId), ("attempt", s_attempt),
            ("coins", Wallet.Instance ? Wallet.Instance.Coins : 0));
    }
    void Update()
    {
        if (Current == State.Playing && !Finished && Distance >= finishDistance) ReachFinish();
    }
    void ReachFinish()
    {
        Finished = true;
        float t = Mathf.Round((Time.time - _startTime) * 10f) / 10f;
        Telemetry.Log("level_complete", ("level_id", LevelId), ("time_s", t),
            ("coins_earned", _coinsEarned), ("score", Score));
        runner.GoToMaxSpeed();
        var audio = AudioService.Instance;
        if (audio) audio.NewBest();
        FinishReached?.Invoke();   // FinishBanner shows "1,200 m! Keep going"
    }
    public void AddPickup()
    {
        if (Current != State.Playing) return;
        _bonus += pickupValue;
        if (Wallet.Instance)
        {
            Wallet.Instance.Earn(coinsPerPickup); _coinsEarned += coinsPerPickup;
        }

    }
    public void Win() => EndRun(State.Won);
    // A death after the finish line still counts as a win, with the full distance.
    public void Lose() => EndRun(Finished ? State.Won : State.Lost);
    void OnPausedChanged(bool paused)
    {
        if (paused == _paused) return; // focus + pause both send true; launch sends false
        _paused = paused;
        if (_resultPending)
        {
            RenewResultCts();                                   // stops a waiting delay
            if (!paused && !_resultDone) _ = GoToResultAsync(_resultCts.Token);
        }
        if (Current == State.Won || Current == State.Lost) return;
        SetState(paused ? State.Paused : State.Playing);
    }
    void EndRun(State end)
    {
        if (Current == State.Won || Current == State.Lost) return;
        SetState(end);
        float t = Mathf.Round((Time.time - _startTime) * 10f) / 10f;
        if (Finished)   // level_complete was already logged at the finish line
            Telemetry.Log("endless_end", ("level_id", LevelId), ("time_s", t),
                ("distance", Distance), ("coins_earned", _coinsEarned), ("score", Score));
        else if (end == State.Won)
            Telemetry.Log("level_complete", ("level_id", LevelId), ("time_s", t),
                ("coins_earned", _coinsEarned), ("score", Score));
        else
            Telemetry.Log("level_fail", ("level_id", LevelId), ("time_s", t),
                ("cause", "obstacle"), ("distance", Distance), ("coins_earned", _coinsEarned));
        runner.enabled = false;
        LastRunWon = end == State.Won;
        LastScore = Score;
        LastRunNewBest = LastScore > HighScore;
        if (LastRunNewBest) { PlayerPrefs.SetInt("highscore", LastScore); PlayerPrefs.Save(); }
        _endTime = Time.time;
        _resultPending = true;
        RenewResultCts();
        if (!_paused) _ = GoToResultAsync(_resultCts.Token); // else OnPausedChanged starts it
    }
    void RenewResultCts()
    {
        if (_resultCts != null) { _resultCts.Cancel(); _resultCts.Dispose(); }
        _resultCts = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
    }
    async Awaitable GoToResultAsync(CancellationToken ct)
    {
        try
        {
            // only the part of the delay not already waited (scaled time skips the pause)
            float remaining = resultDelay - (Time.time - _endTime);
            if (remaining > 0f) await Awaitable.WaitForSecondsAsync(remaining, ct);
            if (_resultDone || _paused || ct.IsCancellationRequested) return;
            _resultDone = true;
            _resultPending = false;
            _ = SceneLoader.Instance.Load("Result", Application.exitCancellationToken);
        }
        catch (OperationCanceledException) { DevLog.Log("[Result] delay canceled (pause or exit)"); }
        catch (Exception e) { Debug.LogException(e); }
    }
    void SetState(State s) { Current = s; StateChanged?.Invoke(s); }
}
