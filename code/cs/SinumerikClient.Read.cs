// DOC
object position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
double typedPosition = client.ReadValue<double>("/Channel/MachineAxis/measPos1[u1, 1]");
Console.WriteLine("Position of axis 1: {0} ({1})", position, typedPosition);

// DOC
object[] positions = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]", count: 3);

foreach (object value in positions)
    Console.WriteLine(value);


// DOC
object[] values = client.ReadValues(
        "/Channel/MachineAxis/measPos1[u1, 1]",
        "/Channel/Parameter/R[u1, 10]");

Console.WriteLine("Position: {0}, R10: {1}", values[0], values[1]);
