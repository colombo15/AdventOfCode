namespace AdventOfCode._2026.Day01;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var crates = new Dictionary<int, int>();
		foreach (var line in input)
		{
			var id = int.Parse(line);
			crates.TryAdd(id, 0);
			crates[id]++;
		}
		var crateArr = crates.ToArray();
		var comparer = Comparer<KeyValuePair<int, int>>.Create((x, y) => y.Value.CompareTo(x.Value));
        Array.Sort(crateArr, comparer);
		Console.WriteLine(crateArr[0].Key * crateArr[1].Key * crateArr[2].Key);
	}

	public void Puzzle2(string[] input)
	{
        var crates = new Dictionary<int, int>();
        foreach (var line in input)
        {
            var id = int.Parse(line);
            crates.TryAdd(id, 0);
            crates[id]++;
        }
        var crateArr = crates.ToArray();
        var comparer = Comparer<KeyValuePair<int, int>>.Create((x, y) => x.Value.CompareTo(y.Value));
        Array.Sort(crateArr, comparer);
        Console.WriteLine(crateArr[0].Key * crateArr[1].Key * crateArr[2].Key);
    }
}
