// DOC
client.StateChanged += (sender, e) => Console.WriteLine(
        "State changed from {0} to {1}.",
        e.OldState,
        e.NewState);

// DOC
client.Disconnected += (sender, e) => Console.WriteLine(
        "{0:T} Disconnected from the controller.",
        DateTime.Now);
