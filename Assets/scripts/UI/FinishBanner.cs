using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// "1,200 m! Keep going" for ~2 s when the run passes the finish line.
// Built at runtime under Canvas/SafeArea (same pattern as OnboardingHint): no scene wiring.
// ResumeGuard pattern: progress lives in fields, the timer stops on pause and continues on
// resume, and it never shows twice in one run.
public class FinishBanner : MonoBehaviour
{
    const string GameScene = "Game";
    const string Text = "1,200 m! Keep going";
    const float HoldTime = 1.6f;
    const float FadeTime = 0.4f;

    CanvasGroup _group;
    GameManager _game;

    CancellationTokenSource _cts;
    bool _paused, _started, _done;
    float _t; // seconds shown so far (scaled time: freezes while paused)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        var active = SceneManager.GetActiveScene();
        if (active.name == GameScene) TryCreate(active);
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == GameScene) TryCreate(scene);
    }

    static void TryCreate(Scene scene)
    {
        if (FindAnyObjectByType<FinishBanner>()) return;

        Transform safeArea = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != "Canvas") continue;
            safeArea = root.transform.Find("SafeArea");
            if (safeArea) break;
        }
        if (!safeArea) { Debug.LogWarning("[Finish] Canvas/SafeArea not found"); return; }

        var go = new GameObject("FinishBanner", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(safeArea, false);
        rt.anchorMin = new Vector2(0.08f, 0.70f);
        rt.anchorMax = new Vector2(0.92f, 0.78f);
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        // under the pause panel
        var pausePanel = safeArea.Find("PausePanel");
        if (pausePanel) rt.SetSiblingIndex(pausePanel.GetSiblingIndex());

        var bg = go.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.55f);
        bg.raycastTarget = false;

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        var trt = (RectTransform)textGo.transform;
        trt.SetParent(rt, false);
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(24f, 8f); trt.offsetMax = new Vector2(-24f, -8f);
        var text = textGo.GetComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.85f, 0.2f);
        text.raycastTarget = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = 28f;
        text.fontSizeMax = 72f;
        text.SetText(Text);

        var banner = go.AddComponent<FinishBanner>();
        banner._group = go.GetComponent<CanvasGroup>();
        banner._group.blocksRaycasts = false;
        banner._group.interactable = false;
        banner._group.alpha = 0f;
    }

    void Start()
    {
        _game = FindAnyObjectByType<GameManager>();
        if (_game)
        {
            _game.FinishReached += OnFinishReached;
            _game.StateChanged += OnStateChanged;
        }
        LifecycleGuard.PausedChanged += OnPausedChanged;
        _paused = LifecycleGuard.IsPaused;
    }

    void OnDestroy()
    {
        if (_game)
        {
            _game.FinishReached -= OnFinishReached;
            _game.StateChanged -= OnStateChanged;
        }
        LifecycleGuard.PausedChanged -= OnPausedChanged;
        if (_cts != null) { _cts.Cancel(); _cts.Dispose(); _cts = null; }
    }

    void OnFinishReached()
    {
        if (_started) return;
        _started = true;
        _group.alpha = 1f;
        RenewCts();
        if (!_paused) _ = ShowAsync(_cts.Token);
    }

    // Run ended (death after the finish): hide at once.
    void OnStateChanged(GameManager.State s)
    {
        if (s != GameManager.State.Won && s != GameManager.State.Lost) return;
        Finish();
    }

    void OnPausedChanged(bool paused)
    {
        if (paused == _paused) return;   // repeat (focus + pause), or launch (false)
        _paused = paused;
        if (!_started || _done) return;
        RenewCts();                      // stop the running timer
        if (!paused) _ = ShowAsync(_cts.Token);
    }

    void RenewCts()
    {
        if (_cts != null) { _cts.Cancel(); _cts.Dispose(); }
        _cts = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);
    }

    async Awaitable ShowAsync(CancellationToken ct)
    {
        try
        {
            const float total = HoldTime + FadeTime;
            for (; _t < total && !_done; _t += Time.deltaTime)
            {
                _group.alpha = _t < HoldTime ? 1f : 1f - (_t - HoldTime) / FadeTime;
                await Awaitable.NextFrameAsync(ct);
            }
            Finish();
        }
        catch (OperationCanceledException) { }
        catch (Exception e) { Debug.LogException(e); }
    }

    void Finish()
    {
        _done = true;
        if (_group) _group.alpha = 0f;
    }
}
