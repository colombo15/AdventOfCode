namespace AdventOfCode._2025.Day01;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var curr = 50;
		var result = 0;
		foreach(var item in input)
		{
			var num = int.Parse(item.AsSpan()[1..]);
			if (item[0] == 'L') num *= -1;
            curr += num;
            while (curr < 0) { curr += 100; }
			while (curr > 99) { curr -= 100; }
			if (curr == 0) result++;
        }
		Console.WriteLine(result);
    }

	public void Puzzle2(string[] input)
	{
        var curr = 50;
        var result = 0;
        foreach (var item in input)
        {
            var num = int.Parse(item.AsSpan()[1..]);
            var left = item[0] == 'L';
            var prev = curr;
            while (num > 99)
            {
                num -= 100;
                result++;
            }
            if (left)
            {
                curr -= num;
                if (prev > 0 && curr <= 0) result++;
            }
            else
            {
                curr += num;
                if (curr > 99) result++;
            }
            num -= 100;
            while (curr < 0) { curr += 100; }
            while (curr > 99) { curr -= 100; }
        }
        Console.WriteLine(result);
    }
}
