namespace AdventOfCode._2026.Day04;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        var count = 0;
		foreach (var barcode in input)
		{
			count += Explore(barcode, 0).Length;
        }
		Console.WriteLine(count);
	}

	public void Puzzle2(string[] input)
	{
		var count = 0;
        var barcode = string.Join("", input);
		for (var i = 1; i < barcode.Length; i++)
		{
			var instructions = barcode[..i];
            if (Verify2(barcode, instructions))
			{
				count = instructions.Length;
				break;
            }
        }
        Console.WriteLine(count);
	}

	private static string Explore(string barcode, int index, string instructions = "")
	{
        if (Verify(barcode, instructions)) return instructions;
        if (index >= barcode.Length) return instructions;

        if (barcode[index] != '?')
		{
			var retval = Explore(barcode, index + 1, instructions + barcode[index]);
			return retval;
        }
		else
		{
            var arr = new string[6];
			arr[0] = Explore(barcode, index + 1, instructions + 'r');
			arr[1] = Explore(barcode, index + 1, instructions + 'o');
			arr[2] = Explore(barcode, index + 1, instructions + 'y');
			arr[3] = Explore(barcode, index + 1, instructions + 'g');
			arr[4] = Explore(barcode, index + 1, instructions + 'b');
			arr[5] = Explore(barcode, index + 1, instructions + 'v');
            var retval = arr.OrderBy(x => x.Length).First();
            return retval;
        }
    }

    private static bool Verify(string barcode, string instructions)
	{
		if (instructions == "") return false;
		for (int i = 0; i < barcode.Length; i++)
		{
			if (barcode[i] != '?' && instructions[i % instructions.Length] != barcode[i])
			{
				return false;
			}
		}
		return true;
	}

    private static bool Verify2(string barcode, string instructions)
    {
        if (instructions == "") return false;
        for (int i = 0; i < barcode.Length; i++)
        {
			var currInst = instructions[i % instructions.Length];
			if (currInst == '?' && barcode[i] != '?')
			{
				var cArray = instructions.ToCharArray();
				cArray[i % instructions.Length] = barcode[i];
				instructions = new string(cArray);
				currInst = barcode[i];
            }
			if (currInst == '?') continue;
            if (barcode[i] != '?' && currInst != barcode[i])
            {
                return false;
            }
        }
        return true;
    }
}
