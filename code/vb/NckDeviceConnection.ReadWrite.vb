'DOC
Dim position As Double = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]")
Dim positions As Double() = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]", count:=3)
connection.WriteDouble("/Channel/Parameter/R[u1, 10]", value:=1.5)

'DOC
Dim parameters As NckModule = NckAreas.Channel.Module(NckModuleType.ArithmeticParameters)
Dim address = New NckAddress(parameters, New NckRange(unit:=1, column:=1, line:=10))
Dim r10 As Double = connection.ReadDouble(address)

Dim userData As NckModule = NckAreas.Channel.Module(NckModuleType.ManufacturerGlobalUserData)
Dim userDataAddress = New NckAddress(userData, address.Range)

'DOC
Dim definitions As DefFile = DefFile.Load("C:\Data\_N_MGUD_DEF")
device.LoadVariables(definitions)
Dim speedLimit As Double = connection.ReadValue(Of Double)("SPEED_LIMIT")
