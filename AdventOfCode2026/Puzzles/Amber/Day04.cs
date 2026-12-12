using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day04 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		var totalRequiredInstructions = 0;
		foreach (var inputLine in input.Lines)
		{
			var requiredInstructionLengthForPartialBarcode = GetRequiredInstructionLengthForPartialBarcode(inputLine);
			totalRequiredInstructions += requiredInstructionLengthForPartialBarcode;
		}

		return totalRequiredInstructions;
	}

	public override int SolvePart2(Input input)
	{
		return GetRequiredInstructionLengthForPartialBarcode(input.FlattenedText);
	}

	private static int GetRequiredInstructionLengthForPartialBarcode(scoped ReadOnlySpan<char> input)
	{
		// Check if only 1 position tops is known
		// If that's the case, we can just fill it with the same letter as the known one so we only require 1 instruction
		var unknownCount = input.Count('?');
		if (unknownCount >= input.Length - 1)
		{
			return 1;
		}

		// due to previous check, we know that both positions have a known letter
		if (input.Length == 2)
		{
			return input[0] == input[1] ? 1 : 2;
		}

		// Just test the pattern for all possible lengths
		// We don't need to know what has to be the actual solution, just whether there's a potential clash between known colors.
		// Start with pattern length of 1 and increase pattern length every time there's a color clash.
		// Unknown colors ('?') act as wildcards, it doesn't matter what color they are as they will always satisfy the pattern.
		// Input colors colliding with pattern unknowns ('?') get replaced with the actual known color
		// Return patternLength when pattern length is deemed feasible
		scoped Span<char> instructionBuffer = stackalloc char[input.Length];
		for (var instructionLength = 1; instructionLength < instructionBuffer.Length + 1; instructionLength++)
		{
			// Reslice the pre-allocated input-length patternbuffer
			var slicedPatternBuffer = instructionBuffer.Slice(0, instructionLength);
			// Copy the first sliced patternbuffer length colors and unknowns from input to pattern.
			// Those will be used as a baseline for testing
			input.Slice(0, instructionLength).CopyTo(slicedPatternBuffer);

			if (TestPatternLength(ref input, slicedPatternBuffer))
			{
				return instructionLength;
			}
		}

		throw new UnreachableException();
	}

	private static bool TestPatternLength(ref ReadOnlySpan<char> input, scoped Span<char> patternBuffer)
	{
		var patternLength = patternBuffer.Length;
		for (var patternStep = 0; patternStep < patternLength; patternStep++)
		{
			// ref-var so we can write straight into the pattern buffer.
			ref var patternBufferStep = ref patternBuffer[patternStep];
			for (var i = patternLength + patternStep; i < input.Length; i += patternLength)
			{
				var inputValue = input[i];
				// Skip if the input value is unknown/wildcard color
				if (inputValue == '?')
				{
					continue;
				}

				// If the pattern contained an unknown/wildcard color, replace it with the now known color
				if (patternBufferStep == '?')
				{
					patternBufferStep = inputValue;
					continue;
				}

				// Test whether there's a possible collision with the now known color in the pattern buffer
				if (input[i] != patternBufferStep)
				{
					return false;
				}
			}
		}

		// Pattern is feasible
		return true;
	}
}