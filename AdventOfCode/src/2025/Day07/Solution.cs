namespace AdventOfCode._2025.Day07;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var result = new HashSet<(int x, int y)>();
		var splitters = ParseInput(input);
		var start = (x: input[0].Length / 2, y: input.Length - 1);
        var currentBreams = new HashSet<(int x, int y)>
        {
            start
        };
		var processed = new HashSet<(int x, int y)>();

        while (currentBreams.Count > 0)
		{
			var beam = currentBreams.FirstOrDefault();
            currentBreams.Remove(beam);
            if (processed.Contains(beam)) continue;
            processed.Add(beam);
            beam = (beam.x, beam.y - 1);
            if (beam.y == 0) continue;
            if (splitters.Contains(beam))
			{
                currentBreams.Add((beam.x - 1, beam.y));
                currentBreams.Add((beam.x + 1, beam.y));
				result.Add(beam);
            }
			else
			{
				currentBreams.Add(beam);
			}
        }

        Console.WriteLine(result.Count);
	}

	public void Puzzle2(string[] input)
	{
		var memo = new Dictionary<(int x, int y), long>();
        var result = Move(input[0].Length / 2, 0);
        Console.WriteLine(result);

		long Move(int x, int y)
		{
			if (memo.TryGetValue((x, y), out long val))
			{
				return val;
			}

			var key = (x, y);
            if (y + 1 >= input.Length)
			{
				memo.Add(key, 1);
            }
			else if (input[y + 1][x] == '^')
			{
				memo.Add(key, Move(x - 1, y + 1) + Move(x + 1, y + 1));
			}
			else
			{
                memo.Add(key, Move(x, y + 1));
            }

            return memo[key];
        }
    }

	private HashSet<(int x, int y)> ParseInput(string[] input)
	{
		var splitters = new HashSet<(int x, int y)>();

		for (var y = 1; y < input.Length; y++)
		{
            for (var x = 0; x < input[0].Length; x++)
            {
				var yFix = input.Length - y - 1;

				if (input[y][x] == '^')
				{
					splitters.Add((x, yFix));
				}
            }
        }
		
		return splitters;
	}
}
