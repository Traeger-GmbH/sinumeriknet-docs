// DOC
using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
    client.Configuration.NumericalController.Features = NckFeatures.Read;
    client.Configuration.LogicController.IsEnabled = false;
    client.Connect();

    object position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
}
