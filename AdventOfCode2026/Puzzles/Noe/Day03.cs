using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day03 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		var count = 0;
		for (var y = 0; y < input.Lines.Length; y++)
		{
			for (var x = 0; x < input.Lines[y].Length; x++)
			{
				if (input.Lines[y][x] == '#')
				{
					count += CountSquares(input.Lines, x, y);
				}
			}
		}

		return count;
	}

	private static int CountSquares(string[] lines, int startX, int startY)
	{
		var count = 0;
		var yLine = lines[startY];
		// If we are at X = 4 and line length is 7, no need to scan more than the two next Y positions
		var yLimit = startY + Math.Min(lines.Length - startY, lines[0].Length - startX);
		for (var y = startY + 1; y < yLimit; y++)
		{
			var line = lines[y].AsSpan();
			if (line[startX] != '#')
			{
				continue;
			}

			var x = startX + (y - startY);

			if (x >= line.Length)
			{
				break;
			}

			if (line[x] != '#')
			{
				continue;
			}

			if (yLine[x] == '#')
			{
				count++;
			}
		}
		return count;
	}

	public override int SolvePart2(Input input)
	{
		var count = 0;
		for (var y = 0; y < input.Lines.Length; y++)
		{
			for (var x = 0; x < input.Lines[y].Length; x++)
			{
				if (input.Lines[y][x] == '#')
				{
					count += CountRotatedSquares(input.Lines, x, y);
				}
			}
		}

		return count;
	}

	private static int CountRotatedSquares(string[] lines, int startX, int startY)
	{
		var count = 0;
		var yLine = lines[startY];
		var limitY = Math.Min(startY + startX + 1, lines.Length);
		var limitX = Math.Min(startX + (lines.Length - startY), yLine.Length);
		// Scan the lower right area of the current position for #
		for (var y = startY; y < limitY; y++)
		{
			var line = lines[y].AsSpan();
			for (var x = startX + 1; x < limitX; x++)
			{
				if (line[x] != '#')
				{
					continue;
				}

				var deltaX = x - startX;
				var deltaY = y - startY;
				if (startY + deltaX >= lines.Length || startX - deltaY < 0 || lines[startY + deltaX][startX - deltaY] != '#')
				{
					continue;
				}

				if (y + deltaX < lines.Length && x - deltaX >= 0 && lines[y + deltaX][x - deltaY] == '#')
				{
					count++;
				}
			}
		}
		return count;
	}
}
