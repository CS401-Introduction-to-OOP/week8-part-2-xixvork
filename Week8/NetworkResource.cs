namespace Variant1;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Network resource '{Name}' is already open.");
            return;
        }

        IsOpen = true;
        Console.WriteLine($"Network resource '{Name}' opened.");
    }

    public override void Close()
    {
        if (!IsOpen)
        {
            Console.WriteLine($"Network resource '{Name}' is already closed.");
            return;
        }

        IsOpen = false;
        Console.WriteLine($"Network resource '{Name}' closed.");
    }

    public void Dispose()
    {
        Console.WriteLine($"Disposing network resource '{Name}'...");
        Close();
    }
}