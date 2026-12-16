'DOC
AddHandler client.StateChanged, Sub(sender, e) Console.WriteLine( _
        "State changed from {0} to {1}.", _
        e.OldState, _
        e.NewState)

'DOC
AddHandler client.Disconnected, Sub(sender, e) Console.WriteLine( _
        "{0:T} Disconnected from the controller.", _
        DateTime.Now)
