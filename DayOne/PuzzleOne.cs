namespace DayOne
{
	public class PuzzleOne : IPuzzle
	{
		public void Solve()
		{
			var lines = FileReader.ReadLines("input.txt");
			var ids = lines.Select(int.Parse);

			var common = new Dictionary<int, int>();

			foreach (var id in ids)
			{
				if (common.TryGetValue(id, out int value))
				{
					common[id] = value + 1;
				} else
				{
					common.Add(id, 1);
				}		
			}

			var ordered = common.OrderByDescending(kv => kv.Value);

			var result = ordered.ElementAt(0).Key * ordered.ElementAt(1).Key * ordered.ElementAt(2).Key;
			Console.WriteLine(result);
		}
	}
}
