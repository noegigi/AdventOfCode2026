using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day04 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		var count = 0;
		for (var i = 0; i < input.Lines.Length; i++)
		{
			count += SolveLine(input.Lines[i]);
		}
		return count;
	}

	private static int SolveLine(ReadOnlySpan<char> line)
	{
		var unknownCount = line.Count('?');
		// Special case: we only have one or 0 letters, so we can put any instruction
		if (unknownCount >= line.Length - 1)
		{
			return 1;
		}

		if (unknownCount == 0)
		{
			var idx = line.Slice(1).IndexOf(line[0]);
			// In the case we have no '?', we can assume segment won't be smaller than the index of the next occurence of the first letter
			// Example: rgbrgbrgbr -> cannot be smaller than 3, as second index of 'r' is 2
			var minLength = idx == -1 ? 1 : idx + 1;

			for (var length = minLength; length < line.Length / 2; length++)
			{
				var split = line.Slice(0, length);
				var remain = line.Slice(line.Length - (line.Length % length));
				// If the last incomplete segment does not match the current one, we know it's not correct
				if (!split.StartsWith(remain))
				{
					continue;
				}

				var intSplitCount = line.Length / length;
				for (var i = 1; i < intSplitCount; i++)
				{
					var segment = line.Slice(i * length, length);
					if (!segment.SequenceEqual(split))
					{
						continue;
					}
				}
				return length;
			}
		}
		else
		{
			Span<char> chars = stackalloc char[line.Length];
loop_length:
			for (var length = 1; length <= (line.Length / 2) + 1; length++)
			{
				var split = line.Slice(0, length);
				split.CopyTo(chars);
				var offset = length;
				while (chars.Contains('?') && offset < line.Length)
				{
					var source = line.Slice(offset, Math.Min(length, line.Length - offset));
					if (!TryCopyValid(source, chars))
					{
						continue loop_length;
					}

					offset += length;
				}

				var remain = line.Slice(line.Length - (line.Length % length));

				if (!LetterStartsWith(chars, remain))
				{
					continue;
				}

				var intSplitCount = line.Length / length;
				for (var i = 1; i < intSplitCount; i++)
				{
					var segment = line.Slice(i * length, length);
					if (!LetterEquals(segment, chars))
					{
						continue loop_length;
					}
				}
				return length;
			}
		}

		return line.Length;
	}

	/// <summary>
	/// Copies only the letters from the source into the destination.
	/// Will return false if a collision occurs (copy a letter onto an existing one)
	/// </summary>
	/// <param name="source">The source to copy from</param>
	/// <param name="destination">The destination span</param>
	/// <returns>True if the copy encountered no overlap, false otherwise</returns>
	private static bool TryCopyValid(ReadOnlySpan<char> source, Span<char> destination)
	{
		for (var i = 0; i < source.Length; i++)
		{
			if (source[i] == '?')
			{
				continue;
			}

			if (destination[i] == '?')
			{
				destination[i] = source[i];
			}
			else if (source[i] != destination[i])
			{
				return false;
			}
		}
		return true;
	}

	private static bool LetterStartsWith(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
	{
		for (var i = 0; i < b.Length; i++)
		{
			if (a[i] == '?' || b[i] == '?')
			{
				continue;
			}

			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private static bool LetterEquals(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
	{
		for (var i = 0; i < a.Length; i++)
		{
			if (a[i] == '?' || b[i] == '?')
			{
				continue;
			}

			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	public override int SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}
}
