'DOC
Dim position As Object = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]")
Dim typedPosition As Double = client.ReadValue(Of Double)("/Channel/MachineAxis/measPos1[u1, 1]")
Console.WriteLine("Position of axis 1: {0} ({1})", position, typedPosition)

'DOC
Dim positions As Object() = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]", count:=3)

For Each value As Object In positions
    Console.WriteLine(value)
Next

'DOC
Dim values As Object() = client.ReadValues( _
        "/Channel/MachineAxis/measPos1[u1, 1]", _
        "/Channel/Parameter/R[u1, 10]")

Console.WriteLine("Position: {0}, R10: {1}", values(0), values(1))
