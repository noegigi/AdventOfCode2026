using System.Diagnostics;
using System.Runtime.ExceptionServices;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Noe;

public class Day05 : HappyPuzzleBase<int>
{
	private enum OperationType : byte
	{
		Append = 0,
		Multiplication = 1,
		Division = 2,
		Replacement = 3,
		Octal = 4,
		Backspace = 5
	}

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
		Span<Operation> operations = stackalloc Operation[10];
		var operationCount = ParseOperations(text, operations);
		operations = operations.Slice(0, operationCount);

		Span<bool> values = stackalloc bool[1000];
		var sum = 0;
		for (var i = 0; i < operations.Length; i++)
		{
			var value = 0;
			ApplyOperation(ref operations[i], ref value);
			for (var j = 0; j < operations.Length; j++)
			{
				var value2 = value;
				ApplyOperation(ref operations[j], ref value2);
				for (var k = 0; k < operations.Length; k++)
				{
					var value3 = value2;
					ApplyOperation(ref operations[k], ref value3);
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

	public override int SolvePart2(Input input)
	{
		var text = input.Text.AsSpan();
		Span<Operation> operations = stackalloc Operation[10];
		var operationCount = ParseOperations(text, operations);
		operations = operations.Slice(0, operationCount);

		var count = 0;
		Span<bool> values = stackalloc bool[10_000];
		ApplyRecursive(ref operations, ref values, ref count, 0);
		return count;
	}

	private static int ParseOperations(ReadOnlySpan<char> text, in Span<Operation> operations)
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
		return i;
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

	private static void ApplyRecursive(ref Span<Operation> operations, ref Span<bool> values, ref int count, int startValue)
	{
		if (values[startValue])
		{
			return;
		}
		else
		{
			values[startValue] = true;
			count += startValue;
		}

		for (var i = 0; i < operations.Length; i++)
		{
			var value = startValue;
			ApplyOperation(ref operations[i], ref value);
			if (value >= 10_000)
			{
				continue;
			}
			ApplyRecursive(ref operations, ref values, ref count, value);
		}
	}

	private static void ApplyOperation(ref Operation operation, ref int value)
	{
		switch (operation.OperationType)
		{
			case OperationType.Multiplication:
				value *= operation.Number;
				break;
			case OperationType.Division:
				value /= operation.Number;
				break;
			case OperationType.Backspace:
				value /= 10;
				break;
			case OperationType.Replacement:
				value = ReplaceNumber(value, operation.Number, operation.Target);
				break;
			case OperationType.Append:
				value = value * 10 + operation.Number;
				break;
			case OperationType.Octal:
				value = ToOctalValue(value);
				break;
		}
	}

	private static int ReplaceNumber(int value, int toReplace, int target)
	{
		var newValue = 0;
		var multiplier = 1;
		do
		{
			var currentNumber = value % 10;
			if (currentNumber == toReplace)
			{
				currentNumber = target;
			}
			newValue += currentNumber * multiplier;
			multiplier *= 10;
			value /= 10;
		} while (value > 0);

		return newValue;
	}

	private static int ToOctalValue(int deciNum)
	{
		var octalNum = 0;
		var countval = 1;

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

	private static int ApplyReverseOperation(ref Operation operation, int value)
	{
		return operation.OperationType switch
		{
			OperationType.Multiplication => value / operation.Number,
			OperationType.Division => value * operation.Number,
			OperationType.Backspace => value *= 10,
			OperationType.Replacement => ReplaceNumber(value, operation.Target, operation.Number),
			OperationType.Append => value / 10,
			OperationType.Octal => FromOctalValue(value),
			_ => value
		};
	}

	private static int FromOctalValue(int octal)
	{
		var decimalNum = 0;
		var countval = 1;

		while (octal != 0)
		{
			// decimals remainder is
			// calculated
			var remainder = octal % 10;

			// storing the decimal value
			decimalNum += remainder * countval;

			// storing exponential value
			countval *= 8;
			octal /= 10;
		}
		return decimalNum;
	}

	private static bool CanMakeNumber(ref Span<Operation> operations, ref Span<bool> values, ref int count, int value)
	{
		if (value == 0 || values[value])
		{
			return false;
		}

		for (var i = 0; i < operations.Length; i++)
		{
			// TODO reverse backspace will cause issues as we lose the last number.
			// A special case need to be done for it
			var temp = ApplyReverseOperation(ref operations[i], value);
			if (temp == value)
			{
				continue;
			}

			if (values[temp])
			{
				return false;
			}

			if (CanMakeNumber(ref operations, ref values, ref count, temp))
			{
				values[temp] = true;
				count += temp;
				return true;
			}
		}
		return false;
	}
}
