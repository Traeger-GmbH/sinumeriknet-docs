// DOC
double position = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]");
double[] positions = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]", count: 3);
connection.WriteDouble("/Channel/Parameter/R[u1, 10]", value: 1.5);

// DOC
NckModule parameters = NckAreas.Channel.Module(NckModuleType.ArithmeticParameters);
var address = new NckAddress(parameters, new NckRange(unit: 1, column: 1, line: 10));
double r10 = connection.ReadDouble(address);

NckModule userData = NckAreas.Channel.Module(NckModuleType.ManufacturerGlobalUserData);
var userDataAddress = new NckAddress(userData, address.Range);

// DOC
DefFile definitions = DefFile.Load(@"C:\Data\_N_MGUD_DEF");
device.LoadVariables(definitions);
double speedLimit = connection.ReadValue<double>("SPEED_LIMIT");
