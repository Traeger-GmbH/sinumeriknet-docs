// DOC
var position = new NcuVariable("/Channel/MachineAxis/measPos1[u1, 1]", name: "Position");
client.ReadVariable(position);
Console.WriteLine("{0}: {1}", position.Name, position.Value);

var parameter = new NcuVariable("/Channel/Parameter/R[u1, 10]");
parameter.Value = 1.5;
client.WriteVariable(parameter);
