'DOC
Dim value As Object = client.ReadValue("DB10.DBW 4")
client.WriteValue("DB10.DBW 4", value:=CShort(42))
