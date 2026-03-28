using Variant3;

var container = new DataContainer<DataItem>();

for (int i = 0; i < 10000; i++)
{
    var item = new DataItem
    {
        Id = $"item-{i}",
        Payload = new byte[1024]
    };

    container.AddItem(item);
}

Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");

GC.Collect();

Console.WriteLine("GC.Collect() was called.");
Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("GC removes objects that are no longer referenced.");
Console.WriteLine("The total size does not change here because all objects are still stored in the container.");