'DOC
client.WriteValue("/Channel/Parameter/R[u1, 10]", value:=1.5)

'DOC
client.WriteValues( _
        New KeyValuePair(Of String, Object)("/Channel/Parameter/R[u1, 10]", 1.5), _
        New KeyValuePair(Of String, Object)("/Channel/Parameter/R[u1, 11]", 2.5))

'DOC
Dim r10 As Double = client.ReadValue(Of Double)("/Channel/Parameter/R[u1, 10]")
client.WriteValue("/Channel/Parameter/R[u1, 10]", value:=r10 + 1)
Dim r0 As Double = client.ReadValue(Of Double)("/Channel/Parameter/R[u1, 0]")
