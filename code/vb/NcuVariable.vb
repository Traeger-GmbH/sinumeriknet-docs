'DOC
Dim position = New NcuVariable("/Channel/MachineAxis/measPos1[u1, 1]", name:="Position")
client.ReadVariable(position)
Console.WriteLine("{0}: {1}", position.Name, position.Value)

Dim parameter = New NcuVariable("/Channel/Parameter/R[u1, 10]")
parameter.Value = 1.5
client.WriteVariable(parameter)
