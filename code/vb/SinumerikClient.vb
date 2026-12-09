'DOC
Imports Sinumerik.Advanced

'DOC
Dim client = New SinumerikClient("s840d.sl://192.168.0.80")

'DOC
client.Connect()

'DOC
'Your code to interact with the controller.

'DOC
client.Disconnect()

'DOC
Using client = New SinumerikClient("s840d.sl://192.168.0.80")
    client.Connect()
    'Your code to interact with the controller.
End Using

'DOC
Using client = New SinumerikClient("s840d.sl://192.168.0.80")
    client.Connect()

    Dim position As Object = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
    Console.WriteLine("Position of axis 1: {0}", position)
End Using
