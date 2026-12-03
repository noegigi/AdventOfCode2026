using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day02 : HappyPuzzleBase<int>
{
	private readonly int[] _preComputedDistances = PrecomputeDistances();

	private const string PATTERN = "roygbv";

	// Is this considered allocation? 
	private static int[] PrecomputeDistances()
	{
		var distances = new int[26 * 26];
		for (var i = 0; i < PATTERN.Length; i++)
		{
			var idx = (PATTERN[i] - 'a');
			var startIndex = idx * 26;
			distances[startIndex + idx] = PATTERN.Length;
			for (var j = 1; j < PATTERN.Length; j++)
			{
				var endIndex = (PATTERN[(j + i) % PATTERN.Length] - 'a');
				distances[startIndex + endIndex] = j;
			}
		}

		return distances;
	}

	private const string PRIORITY_PATTERN = "rvbgyoorvbgyyorvbggyorvbbgyorvvbgyor";

	public override int SolvePart1(Input input)
	{
		var span = input.Lines[0].AsSpan();
		var distance = 0;
		var current = 'r';
		for (var i = 0; i < span.Length; i++)
		{
			var start = (current - 'a') * 26;
			var end = span[i] - 'a';
			distance += _preComputedDistances[start + end];
			current = span[i];
		}
		return distance;
	}

	public override int SolvePart2(Input input)
	{
		var distance = 0;
		Span<int> counts = stackalloc int[26];
		foreach (var c in input.Lines[0])
		{
			counts[(c - 'a')]++;
		}

		var current = 'r';
		foreach (var _ in input.Lines[0])
		{
			var idx = IndexOf(current);
			var i = 0;
			var dest = (PRIORITY_PATTERN[idx * 6] - 'a');
			while (counts[dest] == 0)
			{
				i++;
				dest = (PRIORITY_PATTERN[idx * 6 + i] - 'a');
			}
			counts[dest]--;
			var start = (current - 'a') * 26;
			distance += _preComputedDistances[start + dest];
			current = (char) (dest + 'a');
		}

		return distance;
	}

	private static int IndexOf(char c)
	{
		var i = 0;
		while (PATTERN[i] != c)
		{
			i++;
		}
		return i;
	}
}
