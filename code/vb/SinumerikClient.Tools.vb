'DOC
For Each tool As NckToolInfo In client.GetTools(channel:=1)
    Console.WriteLine("T{0} {1} ({2})", tool.Number, tool.Name, tool.Type)

    For Each edge As NckToolEdgeInfo In tool.Edges.Values
        Console.WriteLine( _
                "  D{0}: length {1}, radius {2}", _
                edge.Number, _
                edge.Data.GeoLength1, _
                edge.Data.GeoRadius)
    Next
Next

'DOC
Dim drill As NckToolInfo = client.CreateTool( _
        channel:=1, _
        type:=NckToolType.TwistDrill, _
        name:="DRILL_8")
Dim readBack As NckToolInfo = client.GetTool(channel:=1, number:=drill.Number)

'DOC
tool.AddEdges(numberOfEdges:=2)
tool.RemoveEdge()

For Each number As Integer In tool.Edges.Keys
    Console.WriteLine("D{0}", number)
Next

'DOC
client.DeleteTool(channel:=1, number:=tool.Number)
