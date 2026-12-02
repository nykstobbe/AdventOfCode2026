namespace DayTwo;

public class PuzzleTwo : IPuzzle
{
	private static readonly string path = "roygbv";

	public void Solve()
	{
		var input = FileReader.ReadLines("input.txt").First();

		var availableInstructions = new Dictionary<Char, int>();

		foreach (var ch in path)
		{
			availableInstructions[ch] = input.Count(instr => instr == ch);
		}
	
		var program = "";
		var current = 'r';

		for (var i = 0; i < input.Length; i++)
		{
			var maxDist = 0;
			var maxDistInstr = 'r';

			foreach (var start in availableInstructions.Keys)
			{
				var dist = 0;
				var pos = path.IndexOf(current);
				var dest = path.IndexOf(start);
				
				if (pos < dest)
				{
					dist = (dest - pos);
				} else
				{
					dist = ((path.Length - pos) + dest);
				}

				if (dist > maxDist)
				{
					maxDist = dist;
					maxDistInstr = start;
				}
			}

			current = maxDistInstr;
			program += maxDistInstr;

			availableInstructions[maxDistInstr] -= 1;

			if (availableInstructions[maxDistInstr] < 1)
			{
				availableInstructions.Remove(maxDistInstr);
			}
		}

		current = 'r';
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
