namespace CodexTray;

internal sealed class CompletionSoundGate
{
    private bool _pending;
    private int _notificationGeneration;

    internal static bool NeedsQuotaCheck(UsageSnapshot? snapshot) =>
        snapshot?.FiveHour?.RemainingPercent is <= 5 || snapshot?.Weekly?.RemainingPercent is <= 5;

    private static bool IsExhausted(UsageSnapshot? snapshot) =>
        snapshot?.FiveHour?.RemainingPercent == 0 || snapshot?.Weekly?.RemainingPercent == 0;

    internal void SuppressPendingCompletion() => _notificationGeneration++;

    internal async Task NotifyStopAsync(UsageSnapshot? snapshot, Func<Task<UsageSnapshot?>> refreshQuota,
        Action playCompletion, CancellationToken cancellationToken)
    {
        // Stops during one pending check share its eventual sound decision.
        if (_pending || cancellationToken.IsCancellationRequested) { return; }
        _pending = true;
        var notificationGeneration = _notificationGeneration;
        try
        {
            if (NeedsQuotaCheck(snapshot))
            {
                var fresh = await refreshQuota();
                if (fresh is not null)
                {
                    snapshot = fresh with
                    {
                        FiveHour = fresh.FiveHour ?? snapshot?.FiveHour,
                        Weekly = fresh.Weekly ?? snapshot?.Weekly
                    };
                }
            }
            if (!cancellationToken.IsCancellationRequested && notificationGeneration == _notificationGeneration && !IsExhausted(snapshot))
            {
                playCompletion();
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Shutdown cancels a queued quota read without playing a delayed cue.
        }
        finally
        {
            _pending = false;
        }
    }
}
