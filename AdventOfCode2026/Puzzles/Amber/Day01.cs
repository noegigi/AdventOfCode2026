using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day01 : HappyPuzzleBase<int>
{
	/// <summary>
	/// Approach:
	/// Parse list line-by-line and increment occurence count where index is number and value is occurence count
	/// keep track of top 3 numbers in stackalloc-ed array in order, first index (0) containing smallest, and the last index (2) containing largest
	///
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	public override int SolvePart1(Input input)
	{
		// Check occurence count per number
		scoped Span<int> occurenceCountPerNumber = stackalloc int[1000];
		foreach (var numberString in input.Lines)
		{
			var number = (numberString[0] - '0') * 100 + (numberString[1] - '0') * 10 + (numberString[2] - '0');
			occurenceCountPerNumber[number]++;
		}

		scoped Span<int> top3Numbers = stackalloc int[3];
		for (var i = 100; i < occurenceCountPerNumber.Length; i++)
		{
			// Skip numbers that have no occurences
			if (occurenceCountPerNumber[i] == 0)
			{
				continue;
			}

			// Add bitshifted occurence count into number so that the occurence count part is the driving factor for sorting
			var combinedNumber = (occurenceCountPerNumber[i] << 16) + i;
			if (combinedNumber <= top3Numbers[0])
			{
				continue;
			}

			if (combinedNumber <= top3Numbers[1])
			{
				top3Numbers[0] = combinedNumber;
				continue;
			}

			top3Numbers[0] = top3Numbers[1];

			if (combinedNumber <= top3Numbers[2])
			{
				top3Numbers[1] = combinedNumber;
				continue;
			}
			top3Numbers[1] = top3Numbers[2];

			top3Numbers[2] = combinedNumber;
		}

		// Multiply bitmasked numbers, bitmasked to remove occurence count part
		return (top3Numbers[0] & 0b1111111111) * (top3Numbers[1] & 0b1111111111) * (top3Numbers[2] & 0b1111111111);
	}

	public override int SolvePart2(Input input)
	{
// Check occurence count per number
		scoped Span<int> occurenceCountPerNumber = stackalloc int[1000];
		foreach (var numberString in input.Lines)
		{
			var number = (numberString[0] - '0') * 100 + (numberString[1] - '0') * 10 + (numberString[2] - '0');
			occurenceCountPerNumber[number]++;
		}

		scoped Span<int> top3Numbers = stackalloc int[3];
		top3Numbers[0] = int.MaxValue;
		top3Numbers[1] = int.MaxValue;
		top3Numbers[2] = int.MaxValue;
		for (var i = 100; i < occurenceCountPerNumber.Length; i++)
		{
			// Skip numbers that have no occurences
			if (occurenceCountPerNumber[i] == 0)
			{
				continue;
			}

			// Add bitshifted occurence count into number so that the occurence count part is the driving factor for sorting
			var combinedNumber = (occurenceCountPerNumber[i] << 16) + i;
			if (combinedNumber >= top3Numbers[0])
			{
				continue;
			}

			if (combinedNumber >= top3Numbers[1])
			{
				top3Numbers[0] = combinedNumber;
				continue;
			}

			top3Numbers[0] = top3Numbers[1];

			if (combinedNumber >= top3Numbers[2])
			{
				top3Numbers[1] = combinedNumber;
				continue;
			}
			top3Numbers[1] = top3Numbers[2];

			top3Numbers[2] = combinedNumber;
		}

		// Multiply bitmasked numbers, bitmasked to remove occurence count part
		return (top3Numbers[0] & 0b1111111111) * (top3Numbers[1] & 0b1111111111) * (top3Numbers[2] & 0b1111111111);
	}
}