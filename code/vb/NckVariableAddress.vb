'DOC
Dim address As NckVariableAddress = Nothing
If NckVariableAddress.TryParse("/Channel/MachineAxis/measPos1[u1, 1]", address) Then
    Console.WriteLine("Valid address: {0}", address)
End If

Dim name As NckVariableName = address.Name
Dim secondAxis As NckVariableAddress = name(u:=1, index:=2)
Dim value As Object = client.ReadValue(secondAxis.ToString())
