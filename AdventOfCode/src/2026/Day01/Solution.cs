namespace AdventOfCode._2026.Day01;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var result = input
            .Select(int.Parse)
			.CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, x) => acc *= x.Key);

		Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        var result = input
            .Select(int.Parse)
             .CountBy(x => x)
             .OrderBy(x => x.Value)
             .Take(3)
             .Aggregate(1, (acc, x) => acc *= x.Key);

        Console.WriteLine(result);
    }
}
