using System;

namespace Caches;


public static class Cache<T> where T : Cache
{
    private static List<T> items = new List<T>();

    public static void Add(T item)
    {
        items.Add(item);
    }

    public static T Get(int id)
    {
        foreach (var item in items)
        {
            if (item.Id == id)
                return item;
        }

        return null;
    }

    public static void Remove(int id)
    {
        T itemToRemove = null;

        foreach (var item in items)
        {
            if (item.Id == id)
            {
                itemToRemove = item;
                break;
            }
        }

        if (itemToRemove != null)
        {
            items.Remove(itemToRemove);
        }
    }
}
