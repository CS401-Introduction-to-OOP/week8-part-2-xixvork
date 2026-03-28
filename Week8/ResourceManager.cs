namespace Variant1;

public class ResourceManager<T> where T : Resource
{
    private readonly List<T> _resources = new();

    public void Add(T resource)
    {
        _resources.Add(resource);
        Console.WriteLine($"Resource '{resource.Name}' added to manager.");
    }

    public void OpenAll()
    {
        Console.WriteLine("Opening all resources...");

        foreach (T resource in _resources)
        {
            resource.Open();
        }
    }

    public void CloseAll()
    {
        Console.WriteLine("Closing all resources...");

        foreach (T resource in _resources)
        {
            resource.Close();
        }
    }
}