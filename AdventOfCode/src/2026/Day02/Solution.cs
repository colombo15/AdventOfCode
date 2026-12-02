namespace AdventOfCode._2026.Day02;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        var result = 0;
        var curr = 0;
        foreach (var c in input[0])
        {
            var next = ToInt(c);
            result += curr == next ? 6 : (6 + (next - curr)) % 6;
            curr = next;
        }
        Console.WriteLine(result);
    }

	public void Puzzle2(string[] input)
	{
        var letterCount = new int[6];
		foreach (var c in input[0]) letterCount[ToInt(c)]++;

        var result = letterCount[0] * 6;
        for (var i = 5; i > 0; i--)
        {
            var travel = 5;
            while (letterCount[i] == 0 && i > 0)
            {
                i--;
                travel--;
            }
            if (i <= 0) break;
            result += ((letterCount[i] - 1) * 6) + travel;
        }

        Console.WriteLine(result);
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
}
