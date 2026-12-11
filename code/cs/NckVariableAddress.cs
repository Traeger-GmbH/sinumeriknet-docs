// DOC
NckVariableAddress address;
if (NckVariableAddress.TryParse("/Channel/MachineAxis/measPos1[u1, 1]", out address))
    Console.WriteLine("Valid address: {0}", address);

NckVariableName name = address.Name;
NckVariableAddress secondAxis = name[u: 1, index: 2];
object value = client.ReadValue(secondAxis.ToString());

