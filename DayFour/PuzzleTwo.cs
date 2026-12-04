namespace DayFour;

public class PuzzleTwo : IPuzzle
{
	private static readonly string availableInstructions = "roygbv";

	public void Solve()
	{
		var input = FileReader.ReadLines("input.txt");

		// this will give a stack overflow error
		var result = ProcessBarcode(string.Join(string.Empty, input));

		Console.WriteLine(result);
	}

	public static int ProcessBarcode(string barcode, int i = 0)
	{
		if (i == barcode.Length)
			return SmallestReturningStr(barcode);

		if (barcode[i] != '?')
			return ProcessBarcode(barcode, i + 1);

		var best = int.MaxValue;
		var chars = barcode.ToCharArray();

		foreach (var ch in availableInstructions)
		{
			chars[i] = ch;
			var cost = ProcessBarcode(new string(chars), i + 1);
			best = Math.Min(best, cost);
		}

		return best;
	}

	public static int SmallestReturningStr(string input)
	{
		var totalLength = input.Length;

		for (var subStrLen = 1; subStrLen < totalLength; subStrLen++)
		{
			var pattern = input[..subStrLen];
			var correct = true;

			for (var j = subStrLen; j < totalLength; j += subStrLen)
			{
				var chunkLen = Math.Min(subStrLen, totalLength - j);

				if (input.Substring(j, chunkLen) != pattern[..chunkLen])
				{
					correct = false;
					break;
				}
			}

			if (correct)
				return subStrLen;
		}    

		return totalLength;
	}
}
