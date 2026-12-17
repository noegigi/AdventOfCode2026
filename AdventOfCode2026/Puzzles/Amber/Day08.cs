using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day08 : HappyPuzzleBase<string>
{
	// Maybe it should be doable to just solve this using some math, backtracking the indexes of [passwordStart, passwordStart + passwordLength[
	// Okay... I couldn't come up with a solution right away so might as well just solve it more algorithmically...

	// Additional note: Having solved part 2 now, the more mathematical approach is apparently almost twice as slow as the more algorithmic one... for the exact same input.
	// I guess that the original implementation can stay then >.<

	// Additional additional note: *sigh* The prior conclusion was based on the SAMPLE input... on the actual puzzle input... the implementation for part 2 is actually faster... roughly 4x :c
	// Oh well... I'll still keep the current implementation around to show that there's multiple roads that lead to Rome. If deemed necessary; it can still be used later on.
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

	// *facepalms*
	// If only I had solved it more mathematically like I described wanting to solve part 1... I could've finished part 2 in minutes...
	// Oh well... here we go I guess.
	// After rereading the the puzzle a few more times, I've concluded that the total sum of characters that get repeated across iterations, is related to the iteration number y = (x (x + 1)) / 2
	// This is also the formula for triangular numbers. Using this... we can start backtrace the iteration on which our position was for each character of the password.
	// https://en.wikipedia.org/wiki/Triangular_number
	public override string SolvePart2(Input input)
	{
		// Extract starting seed
		var seedSpan = input.Lines[0].AsSpan();
		var seed = seedSpan.Slice(6);

		// Extract and parse password start offset
		var passwordStart = 0L;
		var passwordStartSpan = input.Lines[1].AsSpan();
		for (var i = 16; i < passwordStartSpan.Length; i++)
		{
			passwordStart = passwordStart * 10 + (passwordStartSpan[i] - '0');
		}

		// Add the elves-provided password offset
		passwordStart += 100_000_000_000_000;

		// Extract and parse password length
		var passwordLength = 0;
		var passwordLengthSpan = input.Lines[2].AsSpan();
		for (var i = 17; i < passwordLengthSpan.Length; i++)
		{
			passwordLength = passwordLength * 10 + (passwordLengthSpan[i] - '0');
		}

		Span<char> password = stackalloc char[passwordLength];
		for (var i = 0; i < password.Length; i++)
		{
			password[i] = seed[TracebackSeedLetter(passwordStart + i, seed.Length)];
		}

		return password.ToString();
	}

	private static int TracebackSeedLetter(long position, int seedLength)
	{
		while (position > seedLength)
		{
			// Offset the position for the known seedLength
			position -= seedLength;

			// x is the iteration round and y is the position
			// T{x-1} < y <= T{x}
			// (x * (x - 1)) / 2 < y <= (x * (x + 1)) / 2
			// (x^2 - x) < 2y <= (x^2 + x)
			// As 2y is an even integer, we can further rewrite the inequality as
			// (x - 0.5)^2 <2y <= (x + 0.5)^2
			var iteration = (long) Math.Round(Math.Sqrt(2 * position));

			// Given that the seed iteration chunks were appended in reverse order... we correct that while computing the previous position.
			position = iteration * (iteration + 1) / 2 - position + iteration;
		}

		// Yippee, we now have the original seed char index ^^
		return (int) position - 1;
	}
}