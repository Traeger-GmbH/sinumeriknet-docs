'DOC
Dim device = New SinumerikPlcDevice("192.168.0.80", SinumerikDeviceType.SolutionLine)
Dim oneDevice = New SinumerikPlcDevice("192.168.0.80", SinumerikDeviceType.One, rack:=0, slot:=1)

Using connection = device.CreateConnection()
    connection.Open()
    Dim value As Short = connection.ReadInt16("DB10.DBW 20")
End Using
