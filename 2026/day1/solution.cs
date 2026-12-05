string[] data = await File.ReadAllLinesAsync("input.txt");
IEnumerable<int> parsedData = data.Select(int.Parse);

Dictionary<int, int> dict = [];

foreach (var item in parsedData)
{
    if (dict.TryGetValue(item, out int value))
    {
        dict[item] = ++value;
    }
    else
    {
        dict.Add(item, 1);
    }
}

// part 1
var mostUsed = dict.OrderByDescending(static x => x.Value).Take(3);

Console.WriteLine(
    "The most used IDs: [{0}]",
    string.Join(", ", mostUsed.Select(static x => x.Key).Order())
);

int result = mostUsed.Aggregate(1, static (acc, next) => acc * next.Key);

Console.WriteLine("Aggregated sum: {0}", result);

// part 2
var leastUsed = dict.OrderBy(static x => x.Value).Take(3);

Console.WriteLine(
    "The least used IDs: [{0}]",
    string.Join(", ", leastUsed.Select(static x => x.Key).Order())
);

result = leastUsed.Aggregate(1, static (acc, next) => acc * next.Key);

Console.WriteLine("Aggregated sum: {0}", result);
