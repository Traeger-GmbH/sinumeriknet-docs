// DOC
DefFile definitions = DefFile.Load(@"C:\Data\_N_MGUD_DEF");
client.LoadVariables(definitions);
double speedLimit = client.ReadValue<double>("SPEED_LIMIT");

// DOC
double limit = client.ReadValue<double>("SPEED_LIMIT");
client.WriteValue("SPEED_LIMIT", value: limit + 10);
double element = client.ReadValue<double>("TABLE[1, 2]");

// DOC
NckFile file = client.Upload("/_N_DEF_DIR/_N_MGUD_DEF");
client.LoadVariables(DefFile.Load(file));

// DOC
client.Configuration.NumericalController.AutoLoadVariables = true;
client.Connect();
double speedLimit = client.ReadValue<double>("SPEED_LIMIT");

// DOC
foreach (NskLink link in NskFile.Default.Links)
    Console.WriteLine("{0}: {1}", link.Name, link.Token);

client.LoadVariables(@"C:\Data\custom.nsk");

