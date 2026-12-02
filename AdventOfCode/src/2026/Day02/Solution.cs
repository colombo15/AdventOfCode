namespace AdventOfCode._2026.Day02;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        var result = RunProgram(input[0].ToCharArray());
        Console.WriteLine(result);
    }

	public void Puzzle2(string[] input)
	{
		var letterCount = new Dictionary<int, int>
        {
            { 'r', 0 },
            { 'o', 0 },
            { 'y', 0 },
            { 'g', 0 },
            { 'b', 0 },
            { 'v', 0 }
        };
		foreach (var c in input[0])
		{
			letterCount[c]++;
		}

        var result = 25;
        result += letterCount['r'] * 6;
        result += (letterCount['v'] - 1) * 6;
        result += (letterCount['b'] - 1) * 6;
        result += (letterCount['g'] - 1) * 6;
        result += (letterCount['y'] - 1) * 6;
        result += (letterCount['o'] - 1) * 6;

        Console.WriteLine(result);
    }

    private static int RunProgram(char[] program)
    {
        var curr = 'r';
        var result = 0;
        for (var i = 0; i < program.Length; i++)
        {
            result += curr == program[i] ? 6 : (6 + (ToInt(program[i]) - ToInt(curr))) % 6;
            curr = program[i];
        }
        return result;
    }

    private static int ToInt(char c)
    {
        return c switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new NotImplementedException(),
        };
    }

    private static char ToChar(int i)
    {
        return i switch
        {
            0 => 'r',
            1 => 'o',
            2 => 'y',
            3 => 'g',
            4 => 'b',
            5 => 'v',
            _ => throw new NotImplementedException(),
        };
    }
}
