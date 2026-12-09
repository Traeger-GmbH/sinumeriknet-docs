'DOC
client.Connect()
Dim subscription As NcuEventSubscription = client.SubscribeEvents(AddressOf HandleEventReceived)
...
subscription.Unsubscribe()

'DOC
Private Shared Sub HandleEventReceived(ByVal sender As Object, ByVal e As NcuEventReceivedEventArgs)
    Console.WriteLine( _
            "{0} ({1}): {2}", _
            e.Event.EventId, _
            e.Event.State, _
            e.Event.Message)
End Sub


'DOC
client.Configuration.LogicController.Features = _
        client.Configuration.LogicController.Features And Not PlcFeatures.Subscribe
Dim subscription As NcuEventSubscription = client.SubscribeEvents(AddressOf HandleEventReceived)

'DOC
Private Shared Sub HandleAlarmReceived(ByVal sender As Object, ByVal e As NcuEventReceivedEventArgs)
    Dim alarm As NcuEvent = e.Event

    Console.WriteLine( _
            "{0} alarm {1}: {2}", _
            alarm.Source, _
            alarm.EventId, _
            alarm.State)
    Console.WriteLine( _
            "Controller time {0}, received {1:u}", _
            alarm.SourceTimestamp, _
            alarm.LocalTimestamp)

    For Each parameter As Object In alarm.Parameters
        Console.WriteLine("Parameter: {0}", parameter)
    Next
End Sub

'DOC
NcuEventMessage.Culture = New CultureInfo(name:="de-DE")

'DOC
client.LoadMessages("C:\Data\messages.csv")

Dim provider As INcuEventMessageProvider = NcuEventMessageProvider.Load("C:\Data\alarms.com")
NcuEventMessage.RegisterProvider(provider)

'DOC
client.LoadMessages("C:\Data\messages.csv")
client.LoadMessages("C:\Data\alarms.com")

client.SubscribeEvents(Sub(sender, e) Console.WriteLine(e.Event.Message))
