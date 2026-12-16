'DOC
Using client = New SinumerikClient("s840d.sl://192.168.0.80")
    client.Configuration.NumericalController.Features = NckFeatures.Read
    client.Configuration.LogicController.IsEnabled = False
    client.Connect()

    Dim position As Object = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
End Using
