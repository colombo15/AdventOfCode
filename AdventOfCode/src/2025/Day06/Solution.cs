namespace AdventOfCode._2025.Day06;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		long result = 0;
		var problems = ParseInput(input);

		foreach (var problem in problems)
		{
			var calc = long.Parse(problem[0]);
			var multiply = problem[^1] == "*";
			for (var i = 1; i < problem.Length - 1; i++)
			{
				if (multiply)
				{
					calc *= long.Parse(problem[i]);
                }
                else
				{
                    calc += long.Parse(problem[i]);
                }
            }
			result += calc;
        }
        Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        long result = 0;
		var problems = ParseInput2(input);
        foreach (var (digits, mult) in problems)
        {
			long calc = 0;
            for (var i = 0; i < digits[0].Length; i++)
            {
                var cArray = new char[digits.Length];
                var j = 0;
                foreach (var digit in digits)
                {
                    cArray[j++] = digit[i];
                }
                var num = long.Parse(new string(cArray).Trim());
                if (calc == 0)
                {
                    calc = num;
                }
                else
                {
                    if (mult)
                    {
                        calc *= num;
                    }
                    else
                    {
                        calc += num;
                    }
                }
            }
            result += calc;
        }

        Console.WriteLine(result);
	}

	private static List<string[]> ParseInput(string[] input)
	{
		var result = new List<string[]>();

		for (var line = 0; line < input.Length; line++)
		{
			var split = input[line].Split(' ', StringSplitOptions.RemoveEmptyEntries);
			for (var i = 0; i < split.Length; i++)
			{
				if (result.Count == i) result.Add(new string[input.Length]);
				result[i][line] = split[i];
			}
		}

		return result;
    }

    private static List<(string[] digits, bool mult)> ParseInput2(string[] input)
    {
        var result = new List<(string[] digits, bool mult)>();

        var i = 0;
        while (i < input[0].Length)
		{
            var start = i;
            var length = 0;
            var mult = input[^1][i] == '*';
			i++;
			while (i < input[0].Length && input[^1][i] == ' ')
			{
                length++;
				i++;
            }

            if (i == input[0].Length) length++;

            result.Add((new string[input.Length - 1], mult));
            for (var l = 0; l < input.Length - 1; l++)
            {
                result[^1].digits[l] = input[l].Substring(start, length);
            }
        }

        return result;
    }
}
