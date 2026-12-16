'DOC
Dim device = New SinumerikDevice("192.168.0.80", type:=SinumerikDeviceType.SolutionLine)

Using connection = device.CreateConnection()
    AddHandler connection.StateChanged, Sub(sender, e) Console.WriteLine( _
            "{0} -> {1}", _
            e.OldState, _
            e.NewState)

    connection.Open()
    connection.Connect()

    Dim position As Double = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]")
    connection.Close()
End Using
