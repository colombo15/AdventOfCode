namespace AdventOfCode._2025.Day04;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var result = 0;
		var rolls = new HashSet<(int x, int y)>();
		for(var y = input.Length - 1; y >= 0; y--)
		{
            for (var x = 0; x < input[0].Length; x++)
            {
				if (input[y][x] == '@')
				{
					rolls.Add((x, y));
				}
            }
        }

		foreach (var roll in rolls)
		{
			var count = 0;
			if (rolls.Contains((roll.x, roll.y + 1))) count++;
			if (rolls.Contains((roll.x + 1, roll.y + 1))) count++;
			if (rolls.Contains((roll.x + 1, roll.y))) count++;
			if (rolls.Contains((roll.x + 1, roll.y - 1))) count++;
			if (rolls.Contains((roll.x, roll.y - 1))) count++;
			if (rolls.Contains((roll.x - 1, roll.y - 1))) count++;
			if (rolls.Contains((roll.x - 1, roll.y))) count++;
			if (rolls.Contains((roll.x - 1, roll.y + 1))) count++;
			if (count < 4) result++;
        }
		Console.WriteLine(result);
    }

	public void Puzzle2(string[] input)
	{
        var result = 0;
        var rolls = new HashSet<(int x, int y)>();
        for (var y = input.Length - 1; y >= 0; y--)
        {
            for (var x = 0; x < input[0].Length; x++)
            {
                if (input[y][x] == '@')
                {
                    rolls.Add((x, y));
                }
            }
        }

        var last = -1;
        while (last != result)
        {
            last = result;
            var toBeRemoved = new List<(int z, int y)>();
            foreach (var (x, y) in rolls)
            {
                var count = 0;
                if (rolls.Contains((x, y + 1))) count++;
                if (rolls.Contains((x + 1, y + 1))) count++;
                if (rolls.Contains((x + 1, y))) count++;
                if (rolls.Contains((x + 1, y - 1))) count++;
                if (rolls.Contains((x, y - 1))) count++;
                if (rolls.Contains((x - 1, y - 1))) count++;
                if (rolls.Contains((x - 1, y))) count++;
                if (rolls.Contains((x - 1, y + 1))) count++;
                if (count < 4) toBeRemoved.Add((x, y));
            }
            result += toBeRemoved.Count;
            foreach (var roll in toBeRemoved) rolls.Remove(roll);
        }

        Console.WriteLine(result);
    }
}
