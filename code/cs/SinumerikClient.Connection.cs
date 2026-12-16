// DOC
var powerLine = new SinumerikClient("s840d.pl://192.168.0.80");
var solutionLine = new SinumerikClient("s840d.sl://192.168.0.80");
var one = new SinumerikClient("one://192.168.0.80");
var oneWithPlcSlot = new SinumerikClient("one://192.168.0.80?plc-rack=0&plc-slot=1");

// DOC
client.Configuration.LogicController.IsEnabled = false;

// DOC
client.ConnectTimeout = 10000;
client.OperationTimeout = 10000;

// DOC
client.UseWatchDog = true;
client.WatchDogInterval = 2000;

// DOC
using (var client = new SinumerikClient("s840d.sl://192.168.0.80")) {
    try {
        client.Connect();
    }
    catch (NcuException ex) when (ex.InnerException is PlcException plcException) {
        Console.WriteLine("PLC not reachable: {0}", plcException.Code);
    }
    catch (NcuException ex) when (ex.InnerException is NckException nckException) {
        Console.WriteLine("NCK not reachable: {0}", nckException.Code);
    }
}
