using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day08 : HappyPuzzleBase<string>
{
	// Maybe it should be doable to just solve this using some math, backtracking the indexes of [passwordStart, passwordStart + passwordLength[
	// Okay... I couldn't come up with a solution right away so might as well just solve it more algorithmically...
	public override string SolvePart1(Input input)
	{
		// Extract starting seed
		var seedSpan = input.Lines[0].AsSpan();
		var seed = seedSpan.Slice(6);

		// Extract and parse password start offset
		var passwordStart = 0;
		var passwordStartSpan = input.Lines[1].AsSpan();
		for (var i = 16; i < passwordStartSpan.Length; i++)
		{
			passwordStart = passwordStart * 10 + (passwordStartSpan[i] - '0');
		}

		// Extract and parse password length
		var passwordLength = 0;
		var passwordLengthSpan = input.Lines[2].AsSpan();
		for (var i = 17; i < passwordLengthSpan.Length; i++)
		{
			passwordLength = passwordLength * 10 + (passwordLengthSpan[i] - '0');
		}

		Debug.Assert(passwordLength > 0);

		// Copy starting seed into extended seed buffer
		Span<char> extendedSeed = stackalloc char[passwordStart + passwordLength];
		var extendedSeedOffset = 0;
		for (; extendedSeedOffset < seed.Length; extendedSeedOffset++)
		{
			extendedSeed[extendedSeedOffset] = seed[extendedSeedOffset];
		}

		// Expand the seed using the aforementioned rules until required length has been reached.
		for (var i = 0; extendedSeedOffset < extendedSeed.Length; i++)
		{
			var sliceLength = i + 1;
			var sourceSlice = extendedSeed.Slice(i, sliceLength);
			var targetSlice = extendedSeed.Slice(extendedSeedOffset);

			var maxCopyLength = Math.Min(sliceLength, extendedSeed.Length - extendedSeedOffset);
			for (var j = 0; j < maxCopyLength; j++)
			{
				targetSlice[j] = sourceSlice[sourceSlice.Length - j - 1];
			}

			extendedSeedOffset += maxCopyLength;
		}

		return extendedSeed.Slice(extendedSeedOffset - passwordLength - 1, passwordLength).ToString();
	}

	public override string SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}
}