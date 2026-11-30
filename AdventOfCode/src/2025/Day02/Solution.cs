namespace AdventOfCode._2025.Day02;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		long result = 0;
		var ranges = input[0].Split(',')
			.Select(x => { 
				var split = x.Split('-'); 
				return (low: long.Parse(split[0]), high: long.Parse(split[1])); 
			});

		foreach(var (low, high) in ranges)
		{
			for(var i = low; i <= high; i++)
			{
				var s = i.ToString().AsSpan();
				if (s.Length % 2 == 1) continue;
				var mid = s.Length / 2;
				if (s[0..mid].SequenceEqual(s[mid..])) result += i;
			}
		}

		Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        long result = 0;
        var ranges = input[0].Split(',')
            .Select(x => {
                var split = x.Split('-');
                return (low: long.Parse(split[0]), high: long.Parse(split[1]));
            });

        foreach (var (low, high) in ranges)
        {
            for (var num = low; num <= high; num++)
            {
                var s = num.ToString().AsSpan();
				var max = s.Length / 2;
				for (var len = 1; len <= max; len++)
				{
					var fail = false;
					for (var i = 0; i < s.Length - len; i += len)
					{
						if (i + len + len > s.Length)
                        {
                            fail = true;
                            break;
                        }
                        var first = s.Slice(i, len);
						var second = s.Slice(i + len, len);
						if (!first.SequenceEqual(second)) 
						{
							fail = true;
							break;
                        }
					}
					if (!fail)
					{
						result += num;
						break;
					}
				}
            }
        }

        Console.WriteLine(result);
    }
}
