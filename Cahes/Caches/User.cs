using System;

namespace Caches;

public class User : Cache
{
    public string Name { get; set; }="";

    public override void ShowInfo()
    {
        Console.WriteLine($"Id: {Id}, Name: {Name}");
    }
}
