// DOC
try {
    object value = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
    Console.WriteLine("Value: {0}", value);
}
catch (NcuException ex) when (ex.InnerException is NckException nckException) {
    if (nckException.Code == NckStatusCode.NoData)
        Console.WriteLine("The controller provides no data for {0}.", nckException.Type);
    else
        Console.WriteLine("NCK error {0}: {1}", nckException.Code, nckException.Message);
}
catch (NcuException ex) when (ex.InnerException is PlcException plcException) {
    Console.WriteLine("PLC error {0}: {1}", plcException.Code, plcException.Message);
}


// DOC
try {
    client.Connect();
}
catch (NcuException ex) when (ex.InnerException is PlcException plcException) {
    if (plcException.Code == PlcStatusCode.Timeout)
        Console.WriteLine("The PLC does not answer.");
    else if (plcException.Code == PlcStatusCode.SocketError)
        Console.WriteLine("The PLC refuses the connection.");
    else if (plcException.Code == PlcStatusCode.CpuNotFound)
        Console.WriteLine("Rack or slot of the PLC is wrong.");
}
catch (NcuException ex) when (ex.InnerException is NckException nckException) {
    if (nckException.Code == NckStatusCode.Timeout)
        Console.WriteLine("The NCK does not answer.");
    else if (nckException.Code == NckStatusCode.SocketError)
        Console.WriteLine("The NCK refuses the connection.");
}



// DOC
try {
    client.Connect();
    // Your code to interact with the controller.
}
catch (LicenseException ex) {
    Console.WriteLine("License: {0}", ex.Message);
    client.Dispose();
}
