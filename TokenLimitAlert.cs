namespace CodexTray;

// Track each allowance independently. Missing data must not re-arm an exhausted window.
internal sealed class TokenLimitAlert
{
    private bool? _fiveHourExhausted;
    private bool? _weeklyExhausted;

    internal bool IsExhausted => _fiveHourExhausted == true || _weeklyExhausted == true;

    internal bool Observe(UsageSnapshot snapshot)
    {
        var fiveHourReached = ObserveWindow(snapshot.FiveHour, ref _fiveHourExhausted);
        var weeklyReached = ObserveWindow(snapshot.Weekly, ref _weeklyExhausted);
        return fiveHourReached || weeklyReached;
    }

    private static bool ObserveWindow(UsageWindow? window, ref bool? exhausted)
    {
        if (window is null) { return false; }
        var reached = exhausted == false && window.UsedPercent >= 100;
        exhausted = window.UsedPercent >= 100;
        return reached;
    }
}
