// DOC
var setup = new NckPowerLineTraceSetup();
setup.Trace1.Enable(
        axis: NckPowerLineTrace.TraceAxis.X1,
        signal: NckPowerLineTrace.TraceSignal.ActualValueMeasuringSystem1);
setup.Duration = 1000;

var loadedSetup = NckTraceSetup.Load<NckPowerLineTraceSetup>(@"C:\Data\X1.SVT");

// DOC
var session = NckTraceSetup.Load<NckSolutionLineTraceSetup>(@"C:\Data\session.xml");
NckTraceData data = client.RecordTrace(session);

// DOC
var session = new NckSolutionLineTraceSetup();
session.Capture.SampleRate.Ipo1SampleRate = 0.004;
session.Capture.Signals.Add(new NckSolutionLineTraceCapture.SignalSettings {
    Name = "/Channel/MachineAxis/measPos1[u1, 1]",
    DataType = "double"
});

var trigger = session.Capture.Trigger;
trigger.UseStopTrigger = true;

var condition = trigger.StopTrigger.Condition;
condition.Name = "/Channel/MachineAxis/measPos1[u1, 1]";
condition.Mode = NckSolutionLineTraceCapture.TriggerSettings.TriggerConditionMode.GreaterOrEqual;
condition.Level = 100;

// DOC
NckTraceData data = client.RecordTrace(setup);
NckTraceData timedData = client.RecordTrace(setup, duration: TimeSpan.FromSeconds(10));

// DOC
NckTrace trace = client.CreateTrace(setup);
trace.Start();

if (!trace.WaitForCompletion(timeout: TimeSpan.FromMinutes(1)))
    Console.WriteLine("The trace did not end in time.");

trace.Stop();

if (trace.IsFaulted)
    Console.WriteLine("The trace failed.");



// DOC
foreach (NckTraceSignal signal in data.Signals) {
    Console.WriteLine("{0} ({1} ms)", signal.Name, signal.SamplePeriod.TotalMilliseconds);

    foreach (NckTraceSample sample in signal.Samples)
        Console.WriteLine("{0}: {1}", sample.Time, sample.Value);
}

