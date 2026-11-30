using System.Linq;

namespace AdventOfCode._2025.Day09;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
        long result = 0;
        var tiles = ParseInput(input);
		for (var i = 0; i < tiles.Count; i++)
		{
            for (var j = i + 1; j < tiles.Count; j++)
            {
				var curr = GetArea(tiles[i], tiles[j]);
				if (curr > result) result = curr;
            }
        }
        Console.WriteLine(result);
	}

    public void Puzzle2(string[] input)
    {
        long result = 0;
        var tiles = ParseInput(input);
        var tilesHS = tiles.ToHashSet();
        var (allTiles, maxX, maxY) = GenerateAllTiles(tiles);
        var tilePairs = new List<((int x, int y) c1, (int x, int y) c2, long area)>();

        for (var i = 0; i < tiles.Count; i++)
        {
            for (var j = i + 1; j < tiles.Count; j++)
            {
                tilePairs.Add((tiles[i], tiles[j], GetArea(tiles[i], tiles[j])));
            }
        }
        tilePairs = [.. tilePairs.OrderByDescending(x => x.area)];

        foreach (var pair in tilePairs)
        {
            var (c1, c2, area) = pair;
            var c3 = (c1.x, c2.y);
            var c4 = (c2.x, c2.y);

            if (CrossesLine(c1, c3)) continue;
            if (CrossesLine(c1, c4)) continue;
            if (CrossesLine(c2, c3)) continue;
            if (CrossesLine(c2, c4)) continue;

            result = area;
            break;
        }


        Console.WriteLine(result);

        bool CrossesLine((int x, int y) coord1, (int x, int y) coord2)
        {
            var result = false;
            if (coord1.x == coord2.x)
            {
                var x = coord1.x;
                var low = coord1.y > coord2.y ? coord2.y : coord1.y;
                var high = coord1.y > coord2.y ? coord1.y : coord2.y;
                for (var y = low; y < high; y++)
                {
                    if (allTiles.Contains((x, y)) && !allTiles.Contains((x, y - 1)) && !allTiles.Contains((x, y + 1)))
                    {
                        result = true;
                        break;
                    }
                    if (tilesHS.Contains((x, y)) && !allTiles.Contains((x, y - 1)))
                    {
                        result = true;
                        break;
                    }
                }
            }
            else if (coord1.y == coord2.y)
            {
                var y = coord1.y;
                var low = coord1.x > coord2.x ? coord2.x : coord1.x;
                var high = coord1.x > coord2.x ? coord1.x : coord2.x;
                for (var x = low; x < high; x++)
                {
                    if (allTiles.Contains((x, y)) && !allTiles.Contains((x - 1, y)) && !allTiles.Contains((x + 1, y)))
                    {
                        result = true;
                        break;
                    }
                    if (tilesHS.Contains((x, y)) && !allTiles.Contains((x - 1, y)))
                    {
                        result = true;
                        break;
                    }
                }
            }

            return result;
        }
    }

    public static long GetArea((int x, int y) coord1, (int x, int y) coord2)
	{
		long x = Math.Abs(coord1.x - coord2.x) + 1;
        long y = Math.Abs(coord1.y - coord2.y) + 1;
		return x * y;
    }

    public static List<(int x, int y)> ParseInput(string[] input)
	{
		var result = new List<(int x, int y)>();

		foreach (var i in input)
		{
			var split = i.Split(',');
			result.Add((int.Parse(split[0]), int.Parse(split[1])));
		}

        return result;
    }

	public static (HashSet<(int x, int y)> tiles, int maxX, int maxY) GenerateAllTiles(List<(int x, int y)> tiles)
	{
		var result = new HashSet<(int x, int y)>();
        var maxX = 0;
        var maxY = 0;

		for (var i = 0; i < tiles.Count; i++)
		{
			result.Add(tiles[i]);
			var next = tiles[i + 1 == tiles.Count ? 0 : i + 1];
			if (tiles[i].x == next.x)
			{
                var low = tiles[i].y > next.y ? next.y + 1 : tiles[i].y + 1;
                var high = tiles[i].y > next.y ? tiles[i].y : next.y;
                for (var y = low; y < high; y++)
                {
                    if (tiles[i].x > maxX) maxX = tiles[i].x;
                    if (y > maxY) maxY = y;
                    result.Add((tiles[i].x, y));
                }
            }
			else
			{
				var low = tiles[i].x > next.x ? next.x + 1 : tiles[i].x + 1;
				var high = tiles[i].x > next.x ? tiles[i].x : next.x;
                for (var x = low; x < high; x++)
                {
                    if (x > maxX) maxX = x;
                    if (tiles[i].y > maxY) maxY = tiles[i].y;
                    result.Add((x, tiles[i].y));
                }
            }
		}
		return (result, maxX, maxY);
    }
}
