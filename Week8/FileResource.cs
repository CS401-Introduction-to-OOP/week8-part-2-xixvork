namespace Variant1;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        if (IsOpen)
        {
            Console.WriteLine($"File resource '{Name}' is already open.");
            return;
        }

        IsOpen = true;
        Console.WriteLine($"File resource '{Name}' opened.");
    }

    public override void Close()
    {
        if (!IsOpen)
        {
            Console.WriteLine($"File resource '{Name}' is already closed.");
            return;
        }

        IsOpen = false;
        Console.WriteLine($"File resource '{Name}' closed.");
    }

    public void Dispose()
    {
        Console.WriteLine($"Disposing file resource '{Name}'...");
        Close();
    }
}