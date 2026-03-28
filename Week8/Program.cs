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