// DOC
client.WriteValue("/Channel/Parameter/R[u1, 10]", value: 1.5);

// DOC
client.WriteValues(
        new KeyValuePair<string, object>("/Channel/Parameter/R[u1, 10]", 1.5),
        new KeyValuePair<string, object>("/Channel/Parameter/R[u1, 11]", 2.5));

// DOC
double r10 = client.ReadValue<double>("/Channel/Parameter/R[u1, 10]");
client.WriteValue("/Channel/Parameter/R[u1, 10]", value: r10 + 1);
double r0 = client.ReadValue<double>("/Channel/Parameter/R[u1, 0]");
