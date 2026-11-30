using System.Drawing;

namespace AdventOfCode._2025.Day03;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var result = 0;
		foreach (var bank in input)
		{
			var cArray = new char[2] { '1', '1' };
			var save = 0;
            for (var i = 0; i < bank.Length - 1; i++)
			{
				if (bank[i] > cArray[0])
				{
					cArray[0] = bank[i];
					save = i;
                }
				if (cArray[0] == '9') break;
			}
            for (var i = save + 1; i < bank.Length; i++)
            {
                if (bank[i] > cArray[1]) cArray[1] = bank[i];
                if (cArray[1] == '9') break;
            }
            result += int.Parse(new string(cArray));
        }
		Console.WriteLine(result);
	}

	public void Puzzle2(string[] input)
	{
        long result = 0;
        const int size = 12;
        foreach (var bank in input)
        {
            var cArray = new char[size];
            for (var i = 0; i < cArray.Length; i++) cArray[i] = '1';

            var next = -1;
            for (var c = 0; c < cArray.Length; c++)
            {
                for (var i = next + 1; i < bank.Length - size + c + 1; i++)
                {
                    if (bank[i] > cArray[c])
                    {
                        cArray[c] = bank[i];
                        next = i;
                    }
                    if (cArray[c] == '9') break;
                }
            }

            var num = long.Parse(new string(cArray));
            result += num;
        }
        Console.WriteLine(result);
    }
}
