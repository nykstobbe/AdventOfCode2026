namespace DayTwo;

public class PuzzleOne : IPuzzle
{
	private static readonly string path = "roygbv";

	public void Solve()
	{
		var program = FileReader.ReadLines("input.txt").First();

		var current = 'r';
		var totalDistance = 0;
		
		foreach(var ch in program)
		{
			var pos = path.IndexOf(current);
			var dest = path.IndexOf(ch);

			if (pos < dest)
			{
				totalDistance += (dest - pos);
			} else
			{
				totalDistance += ((path.Length - pos) + dest);
			}

			current = ch;
		}

		Console.WriteLine(totalDistance);
	}
}
