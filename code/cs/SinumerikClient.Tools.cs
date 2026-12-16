// DOC
foreach (NckToolInfo tool in client.GetTools(channel: 1)) {
    Console.WriteLine("T{0} {1} ({2})", tool.Number, tool.Name, tool.Type);

    foreach (NckToolEdgeInfo edge in tool.Edges.Values) {
        Console.WriteLine(
                "  D{0}: length {1}, radius {2}",
                edge.Number,
                edge.Data.GeoLength1,
                edge.Data.GeoRadius);
    }
}

// DOC
NckToolInfo drill = client.CreateTool(
        channel: 1,
        type: NckToolType.TwistDrill,
        name: "DRILL_8");
NckToolInfo readBack = client.GetTool(channel: 1, number: drill.Number);

// DOC
tool.AddEdges(numberOfEdges: 2);
tool.RemoveEdge();

foreach (int number in tool.Edges.Keys)
    Console.WriteLine("D{0}", number);


// DOC
client.DeleteTool(channel: 1, number: tool.Number);
