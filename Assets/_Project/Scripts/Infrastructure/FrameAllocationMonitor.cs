using System;
using Unity.Profiling;
using UnityEngine;
using VContainer.Unity;

namespace ClickToEarn.Infrastructure
{
    /// <summary>
    /// Development player builds only (registered in <see cref="GameLifetimeScope"/>).
    /// Reads the "GC Allocated In Frame" counter every frame and logs a summary every
    /// few seconds, so per-frame allocations show up in the player log. Purchases are
    /// expected to allocate (text formatting, save); idle frames should not.
    /// </summary>
    public sealed class FrameAllocationMonitor : IStartable, ITickable, IDisposable
    {
        private const float ReportIntervalSeconds = 5f;
        private const int WarmUpFrames = 60;

        private ProfilerRecorder _recorder;
        private float _nextReportTime;
        private bool _skipNextFrame;
        private int _frames;
        private int _allocatingFrames;
        private long _totalBytes;
        private long _maxBytes;

        public void Start()
        {
            _recorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            _nextReportTime = Time.realtimeSinceStartup + ReportIntervalSeconds;
        }

        public void Tick()
        {
            if (Time.frameCount <= WarmUpFrames)
                return;

            // LastValue is the previous frame; if that frame logged a report, its allocations are ours.
            if (_skipNextFrame)
            {
                _skipNextFrame = false;
                return;
            }

            long bytes = _recorder.LastValue;
            _frames++;
            if (bytes > 0)
            {
                _allocatingFrames++;
                _totalBytes += bytes;
                _maxBytes = Math.Max(_maxBytes, bytes);
            }

            if (Time.realtimeSinceStartup >= _nextReportTime)
            {
                Report();
            }
        }

        public void Dispose() => _recorder.Dispose();

        private void Report()
        {
            string message = $"[FrameAllocationMonitor] {_allocatingFrames}/{_frames} frames allocated, " +
                $"total {_totalBytes} B, max {_maxBytes} B per frame";
            if (_allocatingFrames > 0)
                Debug.LogWarning(message);
            else
                Debug.Log(message);

            _skipNextFrame = true;
            _frames = 0;
            _allocatingFrames = 0;
            _totalBytes = 0;
            _maxBytes = 0;
            _nextReportTime = Time.realtimeSinceStartup + ReportIntervalSeconds;
        }
    }
}
