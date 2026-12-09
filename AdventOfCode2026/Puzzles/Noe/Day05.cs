using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day05 : HappyPuzzleBase<int>
{
	private enum OperationType : byte
	{
		Append,
		Multiplication,
		Division,
		Replacement,
		Octal,
		Backspace
	}

	private const int STR_SIZE = 10;

	[DebuggerDisplay("{OperationType} - {Number} : {Target}")]
	private readonly struct Operation(OperationType operationType, byte number = 0, byte target = 0)
	{
		public readonly OperationType OperationType = operationType;
		public readonly byte Number = number;
		public readonly byte Target = target;
	};

	private static void ParseOperations(ReadOnlySpan<char> text, in Span<Operation> operations)
	{
		var i = 0;
		foreach (var range in text.Split('['))
		{
			if (range.Start.Value == range.End.Value)
			{
				continue;
			}

			var button = text[range];
			button = button.Slice(0, button.Length - 2);
			ParseOperation(button, ref operations[i]);
			i++;
		}
	}

	private static void ParseOperation(ReadOnlySpan<char> button, ref Operation operation)
	{
		operation = button[0] switch
		{
			'*' => new Operation(OperationType.Multiplication, (byte) (button[1] - '0')),
			'/' => new Operation(OperationType.Division, (byte) (button[1] - '0')),
			'o' => new Operation(OperationType.Octal),
			'b' => new Operation(OperationType.Backspace),
			_ => button.Length == 1
				? new Operation(OperationType.Append, (byte) (button[0] - '0'))
				: new Operation(OperationType.Replacement, (byte) (button[0] - '0'), (byte) (button[3] - '0')),
		};
	}

	public override int SolvePart1(Input input)
	{
		var text = input.Text.AsSpan();
		Span<Operation> operations = stackalloc Operation[text.Count('[')];
		ParseOperations(text, operations);

		Span<byte> str = stackalloc byte[STR_SIZE];
		Span<byte> str2 = stackalloc byte[STR_SIZE];
		Span<byte> str3 = stackalloc byte[STR_SIZE];
		Span<bool> values = stackalloc bool[999999];
		var sum = 0;
		for (var i = 0; i < operations.Length; i++)
		{
			str.Clear();
			var value = 0;
			ApplyOperation(operations[i], ref value, ref str);
			for (var j = 0; j < operations.Length; j++)
			{
				var value2 = value;
				str.CopyTo(str2);
				ApplyOperation(operations[j], ref value2, ref str2);
				for (var k = 0; k < operations.Length; k++)
				{
					var value3 = value2;
					str2.CopyTo(str3);
					ApplyOperation(operations[k], ref value3, ref str3);
					if (!values[value3])
					{
						values[value3] = true;
						sum += value3;
					}
				}
			}
		}
		return sum;
	}

	private static void ApplyOperation(in Operation operation, ref int value, ref Span<byte> str)
	{
		switch (operation.OperationType)
		{
			case OperationType.Multiplication:
				value *= operation.Number;
				Stringify(value, ref str);
				break;
			case OperationType.Division:
				value /= operation.Number;
				Stringify(value, ref str);
				break;
			case OperationType.Backspace:
				str.Slice(0, STR_SIZE - 1).CopyTo(str.Slice(1, STR_SIZE - 1));
				value = ParseToInt(str);
				break;
			case OperationType.Replacement:
				var i = 0;
				while (i < str.Length - 1 && str[i] == 0)
				{
					i++;
				}
				for (; i < STR_SIZE; i++)
				{
					if (str[i] == operation.Number)
					{
						str[i] = operation.Target;
					}
				}
				value = ParseToInt(str);
				break;
			case OperationType.Append:
				str.Slice(1, STR_SIZE - 1).CopyTo(str);
				str[^1] = operation.Number;
				value = value * 10 + operation.Number;
				break;
			case OperationType.Octal:
				value = GetOctalValue(value);
				Stringify(value, ref str);
				break;
		}
	}

	private static int GetOctalValue(int deciNum)
	{
		int octalNum = 0, countval = 1;

		while (deciNum != 0)
		{
			// decimals remainder is
			// calculated
			var remainder = deciNum % 8;

			// storing the octalvalue
			octalNum += remainder * countval;

			// storing exponential value
			countval *= 10;
			deciNum /= 8;
		}
		return octalNum;
	}

	private static void Stringify(int value, ref Span<byte> dest)
	{
		for (var i = 0; i < dest.Length; i++)
		{
			dest[i] = (byte) (value / Math.Pow(10, dest.Length - i - 1) % 10);
		}
	}

	private static int ParseToInt(in ReadOnlySpan<byte> str)
	{
		var val = 0;
		for (var i = 0; i < str.Length; i++)
		{
			val += str[i] * (int) Math.Pow(10, str.Length - i - 1);
		}
		return val;
	}

	public override int SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}
}
