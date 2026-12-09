'DOC
Dim partPrograms As NckDirectoryInfo = client.GetDirectory(NckSystemDirectory.PartPrograms)

For Each directory As NckDirectoryInfo In partPrograms.GetDirectories()
    Console.WriteLine("{0}/", directory.Name)
Next

For Each file As NckFileInfo In partPrograms.GetFiles()
    Console.WriteLine("{0}: {1} bytes", file.Name, file.Length)
Next

'DOC
client.CreateDirectory("/_N_WKS_DIR/_N_DEMO_WPD")
client.CreateFile("/_N_WKS_DIR/_N_DEMO_WPD/_N_PART1_MPF")

client.DeleteFile("/_N_WKS_DIR/_N_DEMO_WPD/_N_PART1_MPF")
client.DeleteDirectory("/_N_WKS_DIR/_N_DEMO_WPD")

'DOC
Dim program As NckFile = client.Upload("/_N_MPF_DIR/_N_TEST_MPF")
Dim text As String = Encoding.ASCII.GetString(program.Data.Value.ToArray())
Console.WriteLine(text)

'DOC
Dim data As Byte() = File.ReadAllBytes("C:\Data\TEST.MPF")
Dim program As NckFile = NckFile.Create("/_N_MPF_DIR/_N_TEST_MPF", data)
client.Download("/_N_MPF_DIR/_N_TEST_MPF", program)

'DOC
client.Select("/_N_MPF_DIR/_N_TEST_MPF")
client.Select("/_N_MPF_DIR/_N_TEST_MPF", channel:=2)
