namespace AoC2026.Day01;

internal static class Day01
{
    internal static void Solve()
    {
        var containers = new Dictionary<int, int>();

        foreach (var containerId in File.ReadLines("Day01/input.txt"))
        {
            if (!int.TryParse(containerId, out int id)) continue;
            containers.TryGetValue(id, out int count);
            containers[id] = count + 1;
        }

        // Assuming sort order is irrelevant
        var ranked = containers.OrderByDescending(x => x.Value);

        // Part 1
        Console.WriteLine("Product of the three most common container IDs:");
        Console.WriteLine(ranked.Take(3).Aggregate(1L, (acc, container) => acc * container.Key));

        // Part 2
        Console.WriteLine("Product of the three least common container IDs:");
        Console.WriteLine(ranked.TakeLast(3).Aggregate(1L, (acc, container) => acc * container.Key));
    }
}
