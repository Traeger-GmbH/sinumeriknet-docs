'DOC
Dim definitions As DefFile = DefFile.Load("C:\Data\_N_MGUD_DEF")
client.LoadVariables(definitions)
Dim speedLimit As Double = client.ReadValue(Of Double)("SPEED_LIMIT")

'DOC
Dim limit As Double = client.ReadValue(Of Double)("SPEED_LIMIT")
client.WriteValue("SPEED_LIMIT", value:=limit + 10)
Dim element As Double = client.ReadValue(Of Double)("TABLE[1, 2]")

'DOC
Dim file As NckFile = client.Upload("/_N_DEF_DIR/_N_MGUD_DEF")
client.LoadVariables(DefFile.Load(file))

'DOC
client.Configuration.NumericalController.AutoLoadVariables = True
client.Connect()
Dim speedLimit As Double = client.ReadValue(Of Double)("SPEED_LIMIT")

'DOC
For Each link As NskLink In NskFile.Default.Links
    Console.WriteLine("{0}: {1}", link.Name, link.Token)
Next

client.LoadVariables("C:\Data\custom.nsk")
