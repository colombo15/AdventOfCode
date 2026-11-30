namespace AdventOfCode._2024.Day01;

public class Solution : ISolution
{
    public void Puzzle1(string[] input)
    {
        var result = 0;
        var list1 = new int[input.Length];
        var list2 = new int[input.Length];

        for (var i = 0; i < input.Length; i++)
        {
            var span = input[i].AsSpan();
            list1[i] = int.Parse(span[..5]);
            list2[i] = int.Parse(span.Slice(8, 5));
        }

        Array.Sort(list1);
        Array.Sort(list2);

        for (var i = 0; i < list1.Length; i++)
        {
            result += Math.Abs(list1[i] - list2[i]);
        }

        Console.WriteLine(result);
    }

    public void Puzzle2(string[] input)
    {
        var result = 0;
        var list1 = new int[input.Length];
        var list2 = new Dictionary<int, int>();

        for (var i = 0; i < input.Length; i++)
        {
            var span = input[i].AsSpan();
            list1[i] = int.Parse(span[..5]);
            var val = int.Parse(span.Slice(8, 5));
            if (!list2.TryAdd(val, 1))
            {
                list2[val]++;
            }
        }

        for (var i = 0; i < list1.Length; i++)
        {
            if (list2.TryGetValue(list1[i], out int value))
            {
                result += list1[i] * value;
            }
        }
        Console.WriteLine(result);
    }
}
