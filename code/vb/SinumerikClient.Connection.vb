'DOC
Dim powerLine = New SinumerikClient("s840d.pl://192.168.0.80")
Dim solutionLine = New SinumerikClient("s840d.sl://192.168.0.80")
Dim one = New SinumerikClient("one://192.168.0.80")
Dim oneWithPlcSlot = New SinumerikClient("one://192.168.0.80?plc-rack=0&plc-slot=1")

'DOC
client.Configuration.LogicController.IsEnabled = False

'DOC
client.ConnectTimeout = 10000
client.OperationTimeout = 10000

'DOC
client.UseWatchDog = True
client.WatchDogInterval = 2000

'DOC
Using client = New SinumerikClient("s840d.sl://192.168.0.80")
    Try
        client.Connect()
    Catch ex As NcuException When TypeOf ex.InnerException Is PlcException
        Dim plcException = CType(ex.InnerException, PlcException)
        Console.WriteLine("PLC not reachable: {0}", plcException.Code)
    Catch ex As NcuException When TypeOf ex.InnerException Is NckException
        Dim nckException = CType(ex.InnerException, NckException)
        Console.WriteLine("NCK not reachable: {0}", nckException.Code)
    End Try
End Using
