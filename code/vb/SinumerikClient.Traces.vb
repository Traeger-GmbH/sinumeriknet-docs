'DOC
Dim setup = New NckPowerLineTraceSetup()
setup.Trace1.Enable( _
        axis:=NckPowerLineTrace.TraceAxis.X1, _
        signal:=NckPowerLineTrace.TraceSignal.ActualValueMeasuringSystem1)
setup.Duration = 1000

Dim loadedSetup = NckTraceSetup.Load(Of NckPowerLineTraceSetup)("C:\Data\X1.SVT")

'DOC
Dim session = NckTraceSetup.Load(Of NckSolutionLineTraceSetup)("C:\Data\session.xml")
Dim data As NckTraceData = client.RecordTrace(session)

'DOC
Dim session = New NckSolutionLineTraceSetup()
session.Capture.SampleRate.Ipo1SampleRate = 0.004
session.Capture.Signals.Add(New NckSolutionLineTraceCapture.SignalSettings With { _
    .Name = "/Channel/MachineAxis/measPos1[u1, 1]", _
    .DataType = "double" _
})

Dim trigger = session.Capture.Trigger
trigger.UseStopTrigger = True

Dim condition = trigger.StopTrigger.Condition
condition.Name = "/Channel/MachineAxis/measPos1[u1, 1]"
condition.Mode = NckSolutionLineTraceCapture.TriggerSettings.TriggerConditionMode.GreaterOrEqual
condition.Level = 100

'DOC
Dim data As NckTraceData = client.RecordTrace(setup)
Dim timedData As NckTraceData = client.RecordTrace(setup, duration:=TimeSpan.FromSeconds(10))

'DOC
Dim trace As NckTrace = client.CreateTrace(setup)
trace.Start()

If Not trace.WaitForCompletion(timeout:=TimeSpan.FromMinutes(1)) Then
    Console.WriteLine("The trace did not end in time.")
End If

trace.Stop()

If trace.IsFaulted Then
    Console.WriteLine("The trace failed.")
End If

'DOC
For Each signal As NckTraceSignal In data.Signals
    Console.WriteLine("{0} ({1} ms)", signal.Name, signal.SamplePeriod.TotalMilliseconds)

    For Each sample As NckTraceSample In signal.Samples
        Console.WriteLine("{0}: {1}", sample.Time, sample.Value)
    Next
Next
