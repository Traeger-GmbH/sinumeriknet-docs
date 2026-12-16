// DOC
while (true) {
    try {
        client.Connect();
        break;
    }
    catch (NcuException ex) {
        Console.WriteLine("Connect failed: {0}", ex.Message);
        Thread.Sleep(millisecondsTimeout: 5000);
    }
}

// DOC
while (true) {
    try {
        object position = client.ReadValue("/Channel/MachineAxis/measPos1[u1, 1]");
        Console.WriteLine("Position of axis 1: {0}", position);
    }
    catch (NcuException ex) {
        Console.WriteLine("Read failed: {0}", ex.Message);
    }

    Thread.Sleep(millisecondsTimeout: 1000);
}
