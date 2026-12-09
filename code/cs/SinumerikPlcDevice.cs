// DOC
var device = new SinumerikPlcDevice("192.168.0.80", SinumerikDeviceType.SolutionLine);
var oneDevice = new SinumerikPlcDevice("192.168.0.80", SinumerikDeviceType.One, rack: 0, slot: 1);

using (var connection = device.CreateConnection()) {
    connection.Open();
    short value = connection.ReadInt16("DB10.DBW 20");
}
