namespace AdventOfCode._2026.Day01;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var crates = new Dictionary<string, int>();
		foreach (var line in input)
		{
			crates.TryAdd(line, 0);
			crates[line]++;
		}

		var result = crates
			.OrderByDescending(x => x.Value)
			.Take(3)
			.Aggregate(1, (acc, x) => acc *= int.Parse(x.Key));

        Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        var crates = new Dictionary<string, int>();
        foreach (var line in input)
        {
            crates.TryAdd(line, 0);
            crates[line]++;
        }

        var result = crates
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, x) => acc *= int.Parse(x.Key));

        Console.WriteLine(result);
    }
}
