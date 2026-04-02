using Lure.Models;

namespace Lure.Core;

internal sealed class ActionEngine
{
    public enum EngineState { Idle, Cycling, Holding }

    private CancellationTokenSource? _cts;
    private volatile bool _loopRunning;

    public EngineState CurrentState { get; private set; } = EngineState.Idle;
    public bool HoldRightClick { get; set; }
    public InputMode Mode { get; set; } = InputMode.MouseLeft;

    public event Action<EngineState>? StateChanged;

    public void StartCycle(int holdMs, int releaseMs)
    {
        StopInternal();
        _cts = new CancellationTokenSource();
        CurrentState = EngineState.Cycling;
        StateChanged?.Invoke(CurrentState);
        if (HoldRightClick) KeyboardSimulator.MouseRightDown();
        _ = CycleLoopAsync(holdMs, releaseMs, _cts.Token);
    }

    public void StartHold()
    {
        StopInternal();
        _cts = new CancellationTokenSource();
        CurrentState = EngineState.Holding;
        StateChanged?.Invoke(CurrentState);
        if (HoldRightClick) KeyboardSimulator.MouseRightDown();
        PressDown();
    }

    public void Stop()
    {
        StopInternal();
        if (CurrentState != EngineState.Idle)
        {
            CurrentState = EngineState.Idle;
            StateChanged?.Invoke(CurrentState);
        }
    }

    private void StopInternal()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
        var spin = new SpinWait();
        while (_loopRunning)
        {
            spin.SpinOnce();
        }
        ReleaseAll();
    }

    private async Task CycleLoopAsync(int holdMs, int releaseMs, CancellationToken ct)
    {
        _loopRunning = true;
        try
        {
            while (!ct.IsCancellationRequested)
            {
                PressDown();
                await Task.Delay(holdMs, ct).ConfigureAwait(false);
                ReleaseMain();
                await Task.Delay(releaseMs, ct).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // 正常取消
        }
        finally
        {
            _loopRunning = false;
        }
    }

    private void PressDown()
    {
        if (Mode == InputMode.KeyboardSpace)
            KeyboardSimulator.KeyDown();
        else
            KeyboardSimulator.MouseLeftDown();
    }

    private void ReleaseMain()
    {
        if (Mode == InputMode.KeyboardSpace)
            KeyboardSimulator.KeyUp();
        else
            KeyboardSimulator.MouseLeftUp();
    }

    private void ReleaseAll()
    {
        KeyboardSimulator.MouseLeftUp();
        KeyboardSimulator.MouseRightUp();
        KeyboardSimulator.KeyUp();
    }
}
