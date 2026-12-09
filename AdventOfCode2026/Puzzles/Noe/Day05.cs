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

	private const int STR_SIZE = 3;

	[DebuggerDisplay("{OperationType} - {Number} : {Target}")]
	private readonly struct Operation(OperationType operationType, byte number = 0, byte target = 0)
	{
		public readonly OperationType OperationType = operationType;
		public readonly byte Number = number;
		public readonly byte Target = target;
	};

	public override int SolvePart1(Input input)
	{
		var text = input.Text.AsSpan();
		Span<Operation> operations = stackalloc Operation[text.Count('[')];
		ParseOperations(text, operations);

		Span<byte> str = stackalloc byte[STR_SIZE];

		var sum = 0;
		return sum;
	}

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

	private void ApplyOperation(in Operation operation, ref int value, ref Span<byte> str)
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
				for (var i = 0; i < STR_SIZE; i++)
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
				// TODO do octal thingy
				break;
		}
	}

	private static void Stringify(int value, ref Span<byte> dest)
	{
		dest[STR_SIZE - 3] = (byte) ((value / 100) % 10);
		dest[STR_SIZE - 2] = (byte) ((value / 10) % 10);
		dest[STR_SIZE - 1] = (byte) (value % 10);
	}

	private static int ParseToInt(in ReadOnlySpan<byte> str)
	{
		return str[0] * 100 + str[1] * 10 + str[3];
	}

	public override int SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}
}
