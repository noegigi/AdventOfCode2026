namespace AdventOfCode2026.Common;

public static class ReadOnlySpanExtensions
{
	public static short ParseToShort(this ReadOnlySpan<char> input)
	{
		short number = 0;
		for (var i = 0; i < input.Length; i++)
		{
			var lastDigit = input[i] - '0';
			number = (short) (number * 10 + lastDigit);
		}
		return number;
	}

	public static int ParseToInt(this ReadOnlySpan<char> input)
	{
		var number = 0;
		for (var i = 0; i < input.Length; i++)
		{
			var lastDigit = input[i] - '0';
			number = number * 10 + lastDigit;
		}
		return number;
	}

	public static long ParseToLong(this ReadOnlySpan<char> input)
	{
		var number = 0L;
		for (var i = 0; i < input.Length; i++)
		{
			var lastDigit = input[i] - '0';
			number = number * 10 + lastDigit;
		}
		return number;
	}
}
