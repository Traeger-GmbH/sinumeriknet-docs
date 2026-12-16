// DOC
var device = new SinumerikDevice("192.168.0.80", type: SinumerikDeviceType.SolutionLine);

using (var connection = device.CreateConnection()) {
    connection.StateChanged += (sender, e) => Console.WriteLine(
            "{0} -> {1}",
            e.OldState,
            e.NewState);

    connection.Open();
    connection.Connect();

    double position = connection.ReadDouble("/Channel/MachineAxis/measPos1[u1, 1]");
    connection.Close();
}
