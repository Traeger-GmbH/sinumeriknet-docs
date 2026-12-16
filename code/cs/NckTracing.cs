// DOC
NckTracing.WriteEntry = WriteNckEntry;
NckTracing.Level = NckTracingLevel.All;
NckTracing.IsEnabled = true;

PlcTracing.WriteEntry = WritePlcEntry;
PlcTracing.Level = PlcTracingLevel.All;
PlcTracing.IsEnabled = true;

// DOC
private static void WriteNckEntry(NckTracingLevel level, string message)
{
    Console.WriteLine("NCK {0}: {1}", level, message);
}

private static void WritePlcEntry(PlcTracingLevel level, string message)
{
    Console.WriteLine("PLC {0}: {1}", level, message);
}

// DOC
NckTracing.Level = NckTracingLevel.Error | NckTracingLevel.Warning | NckTracingLevel.Information;
PlcTracing.Level = PlcTracingLevel.Error | PlcTracingLevel.Warning | PlcTracingLevel.Information;

// DOC
var entries = new BlockingCollection<string>();

NckTracing.WriteEntry = (level, message) => entries.Add(string.Format("{0}: {1}", level, message));

var writer = new Thread(() => {
    foreach (string entry in entries.GetConsumingEnumerable())
        Console.WriteLine(entry);
});

writer.IsBackground = true;
writer.Start();

