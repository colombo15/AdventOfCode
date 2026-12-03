namespace AdventOfCode._2026.Day03;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var map = GetTrees(input);
		var gridWidth = input.Length;
		var count = 0;

		foreach (var (x, y) in map)
		{
			for (var i = 1; x + i < gridWidth; i++)
			{
				if (map.Contains((x + i, y)) && map.Contains((x, y + i)) && map.Contains((x + i, y + i)))
				{
                    count++;
                }
            }
		}

		Console.WriteLine(count);
	}

	public void Puzzle2(string[] input)
	{
        var map = GetTrees(input);
        var gridWidth = input.Length;
        var count = 0;

        foreach (var (x, y) in map)
        {
            for (var i = 1; x + i < gridWidth; i++)
            {
				for (var rot = i * -1; rot <= i - 1; rot++)
				{
                    if (map.Contains((x + i, y + rot)) && map.Contains((x - rot, y + i)) && map.Contains((x + i - rot, y + i + rot)))
					{
                        count++;
                    }
                }
            }
        }

        Console.WriteLine(count);
    }

	private static HashSet<(int x, int y)> GetTrees(string[] input)
	{
        var retval = new HashSet<(int x, int y)>();

        for (var i = input.Length - 1; i >= 0; i--)
		{
			for (var j = 0; j < input[i].Length; j++)
			{
				if (input[i][j] == '#')
				{
					var coord = (j, input.Length - i - 1);
                    retval.Add(coord);
				}
			}
		}

		return retval;
	}
}
