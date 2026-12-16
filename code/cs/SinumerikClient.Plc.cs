// DOC
object value = client.ReadValue("DB10.DBW 4");
client.WriteValue("DB10.DBW 4", value: (short)42);
