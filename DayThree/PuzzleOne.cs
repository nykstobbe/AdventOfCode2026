namespace DayThree;

public class PuzzleOne : IPuzzle
{
	public Grid<char>? Grid;

	public void Solve()
	{
		var input = FileReader.ReadLines("input.txt");
		Grid = new Grid<char>(
            [.. input.Select(x => x.ToCharArray().ToList())]
        );

		var total = 0;

		foreach (var (row, i) in Grid.Data.Select((r, i) => (r, i)))
		{
			foreach (var (col, j) in row.Select((c, j) => (c, j)))
			{
				for (var x = 1; x < row.Count - i; x++)
				{
					if (FindSquare(new Coord(i, j), Directions.East, x))
						total++;
				}
			}
		}

		Console.WriteLine(total);
	}

	public bool FindSquare(Coord current, Coord direction, int width)
	{
		if (!Grid.IsInside(current) || Grid.Get(current) != '#')
			return false;
		
		if (direction == Directions.North)
			return true;

		var newDir = Directions.South;

		if (direction == Directions.South)
			newDir = Directions.West;
		if (direction == Directions.West)
			newDir = Directions.North;

		return FindSquare(current + direction * width, newDir, width);
	}
}
