namespace AdventOfCode._2026.Day03;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var treeMap = GetCoords(input);
		var size = input.Length;
		var count = 0;

		foreach (var (x, y) in treeMap)
		{
			for (var i = 1; x + i < size; i++)
			{
				if (treeMap.Contains((x + i, y)) 
					&& treeMap.Contains((x, y + i)) 
					&& treeMap.Contains((x + i, y + i)))
				{
                    count++;
                }
            }
		}

		Console.WriteLine(count);
	}

	public void Puzzle2(string[] input)
	{
        var treeMap = GetCoords(input);
        var size = input.Length;
        var count = 0;

        foreach (var (x, y) in treeMap)
        {
            for (var i = 1; x + i < size; i++)
            {
				for (var rot = i * -1; rot <= i - 1; rot++)
				{
                    if (treeMap.Contains((x + i, y + rot)) 
						&& treeMap.Contains((x - rot, y + i)) 
						&& treeMap.Contains((x + i - rot, y + i + rot)))
					{
                        count++;
                    }
                }
            }
        }

        Console.WriteLine(count);
    }

	private static HashSet<(int x, int y)> GetCoords(string[] input)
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
