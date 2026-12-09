// DOC
using Sinumerik.Advanced;

// DOC
var client = new SinumerikClient("s840d.sl://192.168.0.80");

// DOC
client.Connect();

// DOC
// Your code to interact with the controller.

// DOC
client.Disconnect();

// DOC
using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
    client.Connect();
    // Your code to interact with the controller.
}

// DOC
using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
    client.Connect();

    object position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
    Console.WriteLine("Position of axis 1: {0}", position);
}
