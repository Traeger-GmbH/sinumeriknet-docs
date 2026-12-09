'DOC
NckTracing.WriteEntry = AddressOf WriteNckEntry
NckTracing.Level = NckTracingLevel.All
NckTracing.IsEnabled = True

PlcTracing.WriteEntry = AddressOf WritePlcEntry
PlcTracing.Level = PlcTracingLevel.All
PlcTracing.IsEnabled = True

'DOC
Private Shared Sub WriteNckEntry(ByVal level As NckTracingLevel, ByVal message As String)
    Console.WriteLine("NCK {0}: {1}", level, message)
End Sub

Private Shared Sub WritePlcEntry(ByVal level As PlcTracingLevel, ByVal message As String)
    Console.WriteLine("PLC {0}: {1}", level, message)
End Sub



'DOC
NckTracing.Level = NckTracingLevel.Error Or NckTracingLevel.Warning Or NckTracingLevel.Information
PlcTracing.Level = PlcTracingLevel.Error Or PlcTracingLevel.Warning Or PlcTracingLevel.Information

'DOC
Dim entries = New BlockingCollection(Of String)()

NckTracing.WriteEntry = Sub(level, message) entries.Add(String.Format("{0}: {1}", level, message))

Dim writer = New Thread(Sub()
    For Each entry As String In entries.GetConsumingEnumerable()
        Console.WriteLine(entry)
    Next
End Sub)

writer.IsBackground = True
writer.Start()
