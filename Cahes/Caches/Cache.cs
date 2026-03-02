using System;

namespace Caches;

public abstract class Cache
{
    public int Id { get; set; }

    public abstract void ShowInfo();
}
