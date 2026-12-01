namespace AdventOfCode._2026.Day01;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var crates = new Dictionary<int, int>();
		foreach (var line in input)
		{
			var id = int.Parse(line);
			crates.TryAdd(id, 0);
			crates[id]++;
		}

		var result = crates
			.OrderByDescending(x => x.Value)
			.Take(3)
			.Aggregate(1, (acc, x) => acc *= x.Key);

		Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        var crates = new Dictionary<int, int>();
        foreach (var line in input)
        {
            var id = int.Parse(line);
            crates.TryAdd(id, 0);
            crates[id]++;
        }

        var result = crates
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, x) => acc *= x.Key);

        Console.WriteLine(result);
    }
}
