namespace DayThree;

public class PuzzleTwo : IPuzzle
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
				for (var x = 1; x < Grid.Width; x++)
				{
					for (var y = 0; y <= Grid.Height; y++)
					{
						if (FindSquare(new Coord(j, i), Directions.East, new Coord(x, y)))
							total++;
					}
				}
			}
		}

		Console.WriteLine(total);
		
	}

	public bool FindSquare(Coord current, Coord direction, Coord vector)
	{
		if (!Grid.IsInside(current) || Grid.Get(current) != '#')
			return false;

		if (direction == Directions.North)
			return true;
		
		if (direction == Directions.East)
			return FindSquare(current + vector, Directions.South, new Coord(-vector.Y, vector.X));

		if (direction == Directions.South)
			return FindSquare(current + vector, Directions.West, new Coord(-vector.Y, vector.X));

		if (direction == Directions.West)
			return FindSquare(current + vector, Directions.North, new Coord(-vector.Y, -vector.X));
		
		return false;
	}
}
