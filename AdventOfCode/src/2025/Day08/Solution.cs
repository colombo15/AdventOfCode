namespace AdventOfCode._2025.Day08;

public class Solution : ISolution
{
	public void Puzzle1(string[] input)
	{
		var boxes = input.Select(x => new Junction(x)).ToList();
        var processed = new HashSet<Junction>();

        for (var i = 0; i < 1000; i++)
		{
            boxes.ForEach(x => x.FindClosest(boxes));
            boxes.Sort((x, y) => x.GetDistanceToClosest().CompareTo(y.GetDistanceToClosest()));
            boxes[0].AddClosestToChildren();
        }
		boxes.Sort((x, y) => y.Connections.Count.CompareTo(x.Connections.Count));
		var graphs = boxes.Select(x =>
		{
			var retval = x.GetGraph(processed);
			processed = [.. processed.Union(retval)];
            return retval;
        })
		.OrderByDescending(x => x.Count)
		.ToList();

		Console.WriteLine(graphs[0].Count * graphs[1].Count * graphs[2].Count);
	}

	public void Puzzle2(string[] input)
	{
        var boxes = input.Select(x => new Junction(x)).ToList();
        var processed = new HashSet<Junction>();
		Junction? last = null;
        while (true)
        {
            boxes.ForEach(x => x.FindClosest(boxes));
            boxes.Sort((x, y) => x.GetDistanceToClosest().CompareTo(y.GetDistanceToClosest()));
            boxes[0].AddClosestToChildren();
			if (boxes[0].GetGraph(processed).Count == boxes.Count)
			{
				last = boxes[0];
				break;
			}
        }
        boxes.Sort((x, y) => y.Connections.Count.CompareTo(x.Connections.Count));
        var graphs = boxes.Select(x =>
        {
            var retval = x.GetGraph(processed);
            processed = [.. processed.Union(retval)];
            return retval;
        })
        .OrderByDescending(x => x.Count)
        .ToList();

        Console.WriteLine(last.X * last.Closest!.X);
    }

	private class Junction
	{
		public double X { get; init; }
		public double Y { get; init; }
		public double Z { get; init; }
		public Junction? Closest { get; private set; }
		public HashSet<Junction> Connections { get; private set; }

		public Junction(string input)
		{
			var split = input.Split(',');
			X = double.Parse(split[0]);
			Y = double.Parse(split[1]);
			Z = double.Parse(split[2]);
			Connections = [];
        }

		public double GetDistanceToClosest()
		{
			if (Closest is null) return double.MaxValue;
			return DistanceTo(Closest);
		}

		public void FindClosest(List<Junction> junctions)
		{
			var nearest = double.MaxValue;
			foreach (var junction in junctions)
			{
				if (junction == this) continue;
				var distance = DistanceTo(junction);
				if (distance < nearest && !Connections.Contains(junction))
				{
					nearest = distance;
                    Closest = junction;
                }
			}
        }

        public double DistanceTo(Junction junction)
        {
            var calcX = Math.Pow(X - junction.X, 2.0);
            var calcY = Math.Pow(Y - junction.Y, 2.0);
            var calcZ = Math.Pow(Z - junction.Z, 2.0);
            var distance = Math.Sqrt(calcX + calcY + calcZ);
            return distance;
        }

		public void AddClosestToChildren()
		{
			if (Closest is not null)
			{
                Connections.Add(Closest);
				Closest.Connections.Add(this);
            }
        }

		public HashSet<Junction> GetGraph(HashSet<Junction> processed)
		{
			HashSet<Junction> result = [];
            if (processed.Contains(this)) return result;
            TraverseGraph(result);
            return result;
        }

		public void TraverseGraph(HashSet<Junction> graph)
        {
			graph.Add(this);
            foreach (var connection in Connections)
            {
				if (graph.Add(connection))
				{
                    connection.TraverseGraph(graph);
                }
            }
        }
    }
    
}
