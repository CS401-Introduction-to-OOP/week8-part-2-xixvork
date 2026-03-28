using Variant1;

var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");

var manager = new ResourceManager<Resource>();

manager.Add(file);
manager.Add(network);

manager.OpenAll();

Console.WriteLine();

using (var tempFile = new FileResource("temp.txt"))
{
    tempFile.Open();
    Console.WriteLine("Inside using block.");
}

Console.WriteLine();

manager.CloseAll();

Console.WriteLine("Done.");