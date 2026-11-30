namespace AdventOfCode._2025.Day05;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        var result = 0;
        var (freshIds, ids) = ParseInput(input);

		foreach (var id in ids)
		{
			foreach (var (low, high) in freshIds)
			{
				if (low <= id && id <= high)
				{
					result++;
					break;
				}
			}
		}

        Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        long result = 0;
        var (freshIds, ids) = ParseInput(input, true);
		freshIds.Sort((x, y) => x.low.CompareTo(y.low));

		for (var i = 1; i < freshIds.Count; i++)
		{
			if (freshIds[i].low <= freshIds[i - 1].high && freshIds[i].high <= freshIds[i - 1].high)
			{
				freshIds.RemoveAt(i);
            }
			else if (freshIds[i].low <= freshIds[i - 1].high)
			{
				freshIds[i] = (freshIds[i - 1].high + 1, freshIds[i].high);
				i = 1;
                freshIds.Sort((x, y) => x.low.CompareTo(y.low));
            }
		}

		foreach (var (low, high) in freshIds)
		{
			result += high - low + 1;
		}

        Console.WriteLine(result);
    }

	private static (List<(long low, long high)> freshIds, List<long> ids) ParseInput(string[] input, bool skip = false)
	{
		var freshIds = new List<(long, long)>();
		var ids = new List<long>();

		var i = 0;
		for (;i < input.Length; i++)
		{
			if (input[i] == "") break;
			var split = input[i].Split('-').Select(long.Parse).ToArray();
			freshIds.Add((split[0], split[1]));
        }

		if (!skip)
		{
            for (i++; i < input.Length; i++)
            {
                ids.Add(long.Parse(input[i]));
            }
        }

        return (freshIds, ids);
	}
}
