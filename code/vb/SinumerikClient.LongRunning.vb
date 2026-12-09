'DOC
Do
    Try
        client.Connect()
        Exit Do
    Catch ex As NcuException
        Console.WriteLine("Connect failed: {0}", ex.Message)
        Thread.Sleep(millisecondsTimeout:=5000)
    End Try
Loop


'DOC
Do
    Try
        Dim position As Object = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
        Console.WriteLine("Position of axis 1: {0}", position)
    Catch ex As NcuException
        Console.WriteLine("Read failed: {0}", ex.Message)
    End Try

    Thread.Sleep(millisecondsTimeout:=1000)
Loop

