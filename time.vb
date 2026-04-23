Module time
    ' Persistent state
    Public UtcAtLastFix As DateTime        ' UTC from GPS fix
    Public MonoAtLastFix As Long           ' Stopwatch ticks at that moment
    Public ReadOnly SwFreq As Double = Stopwatch.Frequency

    ' Call this when a new GPS UTC fix arrives
    Public Sub Timing_UpdateGpsFix(gpsUtc As DateTime)
        ' Force the GPS timestamp to be strict UTC
        UtcAtLastFix = DateTime.SpecifyKind(gpsUtc, DateTimeKind.Utc)
        MonoAtLastFix = Stopwatch.GetTimestamp()
    End Sub


    ' Call this whenever you need current UTC for SGP4
    Public Function Timing_GetUtcNow() As DateTime
        Dim nowTicks = Stopwatch.GetTimestamp()
        Dim elapsedTicks = nowTicks - MonoAtLastFix

        Dim elapsedMicro = elapsedTicks * 1_000_000.0 / SwFreq
        Dim addTicks = CLng(elapsedMicro * 10)

        Dim utc = UtcAtLastFix.AddTicks(addTicks)

        ' CRITICAL: force Kind = Utc
        Return DateTime.SpecifyKind(utc, DateTimeKind.Utc)
    End Function


End Module
