using System;
using UnityEngine;

// Logs average and 99th percentile frame time every 600 frames, plus average GPU time.
// GPU time comes from FrameTimingManager and needs Player > Other Settings > Frame Timing Stats ON
// (otherwise it logs "gpu n/a"). Buffers are reused, so there is no per-frame allocation;
// the log string is built once every 600 frames, in Development Builds only (DevLog).
public class FrameTimeSampler : MonoBehaviour
{
    const int N = 600;                 // 10 s at 60 fps
    readonly float[] _ms = new float[N];
    readonly float[] _sorted = new float[N];
    readonly FrameTiming[] _timing = new FrameTiming[1];
    int _i;
    double _gpuSum;
    int _gpuN;

    void Update()
    {
        FrameTimingManager.CaptureFrameTimings();
        if (FrameTimingManager.GetLatestTimings(1, _timing) > 0 && _timing[0].gpuFrameTime > 0.0)
        {
            _gpuSum += _timing[0].gpuFrameTime;
            _gpuN++;
        }

        _ms[_i++] = Time.unscaledDeltaTime * 1000f;
        if (_i < N) return;
        _i = 0;
        Array.Copy(_ms, _sorted, N);
        Array.Sort(_sorted);           // reused buffer, no garbage
        float sum = 0f;
        for (int k = 0; k < N; k++) sum += _sorted[k];
        float p99 = _sorted[Mathf.FloorToInt(0.99f * (N - 1))];
        string gpu = _gpuN > 0 ? (_gpuSum / _gpuN).ToString("F2") : "n/a";
        DevLog.Log($"[Baseline] avg {sum / N:F2} ms  p99 {p99:F2} ms  gpu {gpu} ms");
        _gpuSum = 0.0;
        _gpuN = 0;
    }
}
