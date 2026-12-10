'DOC
Try
    Dim value As Object = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
    Console.WriteLine("Value: {0}", value)
Catch ex As NcuException When TypeOf ex.InnerException Is NckException
    Dim nckException = CType(ex.InnerException, NckException)
    If nckException.Code = NckStatusCode.NoData Then
        Console.WriteLine("The controller provides no data for {0}.", nckException.Type)
    Else
        Console.WriteLine("NCK error {0}: {1}", nckException.Code, nckException.Message)
    End If
Catch ex As NcuException When TypeOf ex.InnerException Is PlcException
    Dim plcException = CType(ex.InnerException, PlcException)
    Console.WriteLine("PLC error {0}: {1}", plcException.Code, plcException.Message)
End Try

'DOC
Try
    client.Connect()
Catch ex As NcuException When TypeOf ex.InnerException Is PlcException
    Dim plcException = CType(ex.InnerException, PlcException)
    If plcException.Code = PlcStatusCode.Timeout Then
        Console.WriteLine("The PLC does not answer.")
    ElseIf plcException.Code = PlcStatusCode.SocketError Then
        Console.WriteLine("The PLC refuses the connection.")
    ElseIf plcException.Code = PlcStatusCode.CpuNotFound Then
        Console.WriteLine("Rack or slot of the PLC is wrong.")
    End If
Catch ex As NcuException When TypeOf ex.InnerException Is NckException
    Dim nckException = CType(ex.InnerException, NckException)
    If nckException.Code = NckStatusCode.Timeout Then
        Console.WriteLine("The NCK does not answer.")
    ElseIf nckException.Code = NckStatusCode.SocketError Then
        Console.WriteLine("The NCK refuses the connection.")
    End If
End Try

'DOC
Try
    client.Connect()
    'Your code to interact with the controller.
Catch ex As LicenseException
    Console.WriteLine("License: {0}", ex.Message)
    client.Dispose()
End Try

