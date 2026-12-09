// DOC
client.Connect();
NcuEventSubscription subscription = client.SubscribeEvents(HandleEventReceived);
...
subscription.Unsubscribe();

// DOC
private static void HandleEventReceived(object sender, NcuEventReceivedEventArgs e)
{
    Console.WriteLine(
            "{0} ({1}): {2}",
            e.Event.EventId,
            e.Event.State,
            e.Event.Message);
}

// DOC
client.Configuration.LogicController.Features &= ~PlcFeatures.Subscribe;
NcuEventSubscription subscription = client.SubscribeEvents(HandleEventReceived);


// DOC
private static void HandleAlarmReceived(object sender, NcuEventReceivedEventArgs e)
{
    NcuEvent alarm = e.Event;

    Console.WriteLine(
            "{0} alarm {1}: {2}",
            alarm.Source,
            alarm.EventId,
            alarm.State);
    Console.WriteLine(
            "Controller time {0}, received {1:u}",
            alarm.SourceTimestamp,
            alarm.LocalTimestamp);

    foreach (object parameter in alarm.Parameters)
        Console.WriteLine("Parameter: {0}", parameter);
}

// DOC
NcuEventMessage.Culture = new CultureInfo(name: "de-DE");

// DOC
client.LoadMessages(@"C:\Data\messages.csv");

INcuEventMessageProvider provider = NcuEventMessageProvider.Load(@"C:\Data\alarms.com");
NcuEventMessage.RegisterProvider(provider);

// DOC
client.LoadMessages(@"C:\Data\messages.csv");
client.LoadMessages(@"C:\Data\alarms.com");

client.SubscribeEvents((sender, e) => Console.WriteLine(e.Event.Message));
