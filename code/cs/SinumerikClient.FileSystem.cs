// DOC
NckDirectoryInfo partPrograms = client.GetDirectory(NckSystemDirectory.PartPrograms);

foreach (NckDirectoryInfo directory in partPrograms.GetDirectories())
    Console.WriteLine("{0}/", directory.Name);

foreach (NckFileInfo file in partPrograms.GetFiles())
    Console.WriteLine("{0}: {1} bytes", file.Name, file.Length);



// DOC
client.CreateDirectory("/_N_WKS_DIR/_N_DEMO_WPD");
client.CreateFile("/_N_WKS_DIR/_N_DEMO_WPD/_N_PART1_MPF");

client.DeleteFile("/_N_WKS_DIR/_N_DEMO_WPD/_N_PART1_MPF");
client.DeleteDirectory("/_N_WKS_DIR/_N_DEMO_WPD");

// DOC
NckFile program = client.Upload("/_N_MPF_DIR/_N_TEST_MPF");
string text = Encoding.ASCII.GetString(program.Data.Value.ToArray());
Console.WriteLine(text);

// DOC
byte[] data = File.ReadAllBytes(@"C:\Data\TEST.MPF");
NckFile program = NckFile.Create("/_N_MPF_DIR/_N_TEST_MPF", data);
client.Download("/_N_MPF_DIR/_N_TEST_MPF", program);

// DOC
client.Select("/_N_MPF_DIR/_N_TEST_MPF");
client.Select("/_N_MPF_DIR/_N_TEST_MPF", channel: 2);
