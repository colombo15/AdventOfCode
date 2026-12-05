namespace AdventOfCode._2026.Day05;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        var result = new HashSet<int> { 0 };
        var commands = input[0].Split(' ');
        foreach (var c1 in commands)
        {
            var curr = 0;
            curr = RunCmd(curr, c1);
            result.Add(curr);
            foreach (var c2 in commands)
            {

                var curr2 = RunCmd(curr, c2);
                result.Add(curr2);
                foreach (var c3 in commands)
                {
                    var curr3 = RunCmd(curr2, c3);
                    result.Add(curr3);
                }
            }
        }
        Console.WriteLine(result.Sum());
	}

	public void Puzzle2(string[] input)
	{
        var result = new HashSet<int> { 0 };
        var commands = input[0].Split(' ');
        HashSet<(int index, int value)> memo = [];
        for (var i = 0; i < commands.Length; i++)
        {
            Explore(memo, result, commands, i, 0);
        }
        Console.WriteLine(result.Sum());
    }

    public static void Explore(HashSet<(int index, int value)> memo, HashSet<int> hs, string[] instructions, int index, int value)
    {
        if (!memo.Add((index, value))) return;
        var next = RunCmd(value, instructions[index], true);
        if (next == -1 || next == 0) return;
        if (!hs.Add(next)) return;
        for (var i = 0; i < instructions.Length; i++)
        {
            Explore(memo, hs, instructions, i, next);
        }
    }

	private static int RunCmd(int curr, string cmd, bool failsafe = false)
	{
		if (cmd.Contains('*')) return Mult(curr, cmd, failsafe);
        if (cmd.Contains('/')) return Div(curr, cmd, failsafe);
        if (cmd.Contains('-')) return Replace(curr, cmd, failsafe);
        if (cmd.Contains('o')) return Oct(curr, failsafe);
        if (cmd.Contains('b')) return Bskp(curr, failsafe);
        return Append(curr, cmd, failsafe);
    }

    private static int Append(int curr, string cmd, bool failsafe)
	{
		if (curr == 0) return int.Parse(cmd[1..^1]);
        var retval = int.Parse(curr.ToString() + cmd[1..^1]);
        if (failsafe && retval > 9999) return -1;
        return retval;
    }

    private static int Mult(int curr, string cmd, bool failsafe)
    {
        var retval = curr * int.Parse(cmd[2..^1]);
        if (failsafe && retval > 9999) return -1;
        return retval;
    }

    private static int Div(int curr, string cmd, bool failsafe)
    {
        var retval = (int)Math.Floor(curr / double.Parse(cmd[2..^1]));
        if (failsafe && retval > 9999) return -1;
        return retval;
    }

    private static int Replace(int curr, string cmd, bool failsafe)
    {
		var split = cmd.Split("->");
        var retval = int.Parse(curr.ToString().Replace(split[0][1..], split[1][..^1]));
        if (failsafe && retval > 9999) return -1;
        return retval;
    }

    private static int Oct(int curr, bool failsafe)
    {
        var retval = int.Parse(Convert.ToString(curr, 8));
        if (failsafe && retval > 9999) return -1;
        return retval;
    }

    private static int Bskp(int curr, bool failsafe)
    {
        var retval = curr / 10;
        if (failsafe && retval > 9999) return -1;
        return retval;
    }
}
