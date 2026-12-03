using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day01 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		Span<(short Count, short Number)> numbers = stackalloc (short, short)[3];
		Span<short> counts = stackalloc short[999];
		foreach (var line in input.Lines)
		{
			var i = line.ParseToShort();
			var c = ++counts[i];
		}

		for (short i = 0; i < 999; i++)
		{
			var c = counts[i];
			if (c <= numbers[0].Count)
			{
				continue;
			}

			if (c <= numbers[1].Count)
			{
				numbers[0].Number = i;
				numbers[0].Count = c;
				continue;
			}

			if (c <= numbers[2].Count)
			{
				numbers[0] = numbers[1];
				numbers[1].Number = i;
				numbers[1].Count = c;
				continue;
			}

			numbers[0] = numbers[1];
			numbers[1] = numbers[2];
			numbers[2].Number = i;
			numbers[2].Count = c;
		}

		return numbers[0].Number * numbers[1].Number * numbers[2].Number;
	}

	public override int SolvePart2(Input input)
	{
		Span<(short Count, short Number)> numbers = stackalloc (short, short)[3];
		Span<short> counts = stackalloc short[999];
		counts.Fill(short.MaxValue);
		foreach (var line in input.Lines)
		{
			var i = line.ParseToShort();
			var c = ++counts[i];
		}

		for (short i = 0; i < 999; i++)
		{
			var c = counts[i];
			if (c >= numbers[0].Count)
			{
				continue;
			}

			if (c >= numbers[1].Count)
			{
				numbers[0].Number = i;
				numbers[0].Count = c;
				continue;
			}

			if (c >= numbers[2].Count)
			{
				numbers[0] = numbers[1];
				numbers[1].Number = i;
				numbers[1].Count = c;
				continue;
			}

			numbers[0] = numbers[1];
			numbers[1] = numbers[2];
			numbers[2].Number = i;
			numbers[2].Count = c;
		}

		return numbers[0].Number * numbers[1].Number * numbers[2].Number;
	}
}
