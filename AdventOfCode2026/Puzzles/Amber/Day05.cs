using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day05 : HappyPuzzleBase<int>
{
	// Plan of attack
	// Parse all buttons (from now on transformers) into stackalloc-ed int/short array
	// A bitshifted number encoding will be used to represent each button (as I can't stackalloc interface types)
	// 4 most significant bits are used to encode the type (there are 6 types of transformers)
	//	0 = static
	//	1 = multiplication
	//	2 = division
	//	3 = substitution
	//	4 = octal
	//	5 = backspace
	// for transformers requiring 1 operand, use the 4 least significant bits
	// for transformers requiring 2 operandds, use bits 0-3 for operand 1 and bits 4-7 for operand 2

	// As for the combination building, we know that we will ALWAYS have to start with a static number transformer
	// (or a substitution transformer for 0 -> x) due to all other transformers ending up in a NO-OP bc of 0.
	// Backspace can only be used as third option due to it's resetting to 0 nature
	public override int SolvePart1(Input input)
	{
		// Assuming a fancy microwave will have a max of 10 buttons total
		Span<int> encodedButtons = stackalloc int[10];
		var encodedButtonsCount = 0;

		// This is just a premature optimization for the transformer graph
		// Isolated static button transformers as well as substitution transformers that substitute 0 -> X
		Span<int> encodedStartingButtons = stackalloc int[4];
		var encodedStartingButtonsCount = 0;

		// Skip 0 because known to be '['
		var inputFlattenedText = input.Text.AsSpan();
		for (var i = 1; i < inputFlattenedText.Length; i++)
		{
			var buttonCharacter = inputFlattenedText[i];
			switch (buttonCharacter)
			{
				case '*':
					encodedButtons[encodedButtonsCount++] = 1 << 28 | inputFlattenedText[i + 1] - '0';
					i += 4;
					break;
				case '/':
					encodedButtons[encodedButtonsCount++] = 2 << 28 | inputFlattenedText[i + 1] - '0';
					i += 4;
					break;
				case 'o':
					encodedButtons[encodedButtonsCount++] = 4 << 28;
					i += 5;
					break;
				case 'b':
					encodedButtons[encodedButtonsCount++] = 5 << 28;
					i += 6;
					break;
				default:
					var operand = buttonCharacter - '0';
					if (inputFlattenedText[i + 1] == '-')
					{
						var encodedButton = 3 << 28 | (inputFlattenedText[i + 3] - '0') << 4 | operand;
						encodedButtons[encodedButtonsCount++] = encodedButton;

						// Only add to starting transformer set if the value being substituted is 0, would otherwise end up being a NO-OP
						if (operand == 0)
						{
							encodedStartingButtons[encodedStartingButtonsCount++] = encodedButton;
						}

						i += 6;
					}
					else
					{
						encodedButtons[encodedButtonsCount++] = operand;
						encodedStartingButtons[encodedStartingButtonsCount++] = operand;
						i += 3;
					}

					break;
			}
		}

		// Slice encoded buttons span to the length of the button count
		encodedButtons = encodedButtons.Slice(0, encodedButtonsCount);

		encodedButtons.Sort();

		Span<bool> microwavedNumbers = stackalloc bool[1000];
		// Span<int> microwavedNumbers = stackalloc int[512];
		// var microwavedNumbersCount = 0;
		var sumOfMicrowavedNumbers = 0;


		for (var i = 0; i < encodedStartingButtonsCount; i++)
		{
			var firstLevelTransformer = encodedStartingButtons[i];
			var firstLevel = ApplyTransformer(0, firstLevelTransformer);
			Debug.WriteLine("First transformer: {0}, 0 => {1}", Debug_DescribeTransformer(firstLevelTransformer), firstLevel);
			Debug.Indent();

			AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, firstLevel);

			// As the encoded buttons are sorted by type foremost... exclude the (assumed) singular backspace transformer on second level
			for (var j = 0; j < encodedButtonsCount - 1; j++)
			{
				var secondLevelTransformer = encodedButtons[j];
				var secondLevel = ApplyTransformer(firstLevel, secondLevelTransformer);
				Debug.WriteLine("Second transformer: {0}, {1} => {2}", Debug_DescribeTransformer(secondLevelTransformer), firstLevel, secondLevel);
				Debug.Indent();

				AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, secondLevel);

				for (var k = 0; k < encodedButtonsCount; k++)
				{
					var thirdLevelTransformer = encodedButtons[k];
					var thirdLevel = ApplyTransformer(secondLevel, thirdLevelTransformer);
					Debug.WriteLine("Third transformer: {0}, {1} => {2}", Debug_DescribeTransformer(thirdLevelTransformer), secondLevel, thirdLevel);

					AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, thirdLevel);
				}

				Debug.Unindent();
			}

			Debug.Unindent();
		}

		return sumOfMicrowavedNumbers;
	}

	// See explanation on part 1, as it mostly similar
	public override int SolvePart2(Input input)
	{
		// Assuming max of 10 buttons, will
		Span<int> encodedButtons = stackalloc int[10];
		var encodedButtonsCount = 0;

		// This is just a premature optimization for the transformer graph
		// Isolated static button transformers as well as substitution transformers that substitute 0 -> X
		Span<int> encodedStartingButtons = stackalloc int[4];
		var encodedStartingButtonsCount = 0;

		// Skip 0 because known to be '['
		var inputFlattenedText = input.Text.AsSpan();
		for (var i = 1; i < inputFlattenedText.Length; i++)
		{
			var buttonCharacter = inputFlattenedText[i];
			switch (buttonCharacter)
			{
				case '*':
					encodedButtons[encodedButtonsCount++] = 1 << 28 | inputFlattenedText[i + 1] - '0';
					i += 4;
					break;
				case '/':
					encodedButtons[encodedButtonsCount++] = 2 << 28 | inputFlattenedText[i + 1] - '0';
					i += 4;
					break;
				case 'o':
					encodedButtons[encodedButtonsCount++] = 4 << 28;
					i += 5;
					break;
				case 'b':
					encodedButtons[encodedButtonsCount++] = 5 << 28;
					i += 6;
					break;
				default:
					var operand = buttonCharacter - '0';
					if (inputFlattenedText[i + 1] == '-')
					{
						var encodedButton = 3 << 28 | (inputFlattenedText[i + 3] - '0') << 4 | operand;
						encodedButtons[encodedButtonsCount++] = encodedButton;

						// Only add to starting transformer set if the value being substituted is 0, would otherwise end up being a NO-OP
						if (operand == 0)
						{
							encodedStartingButtons[encodedStartingButtonsCount++] = encodedButton;
						}

						i += 6;
					}
					else
					{
						encodedButtons[encodedButtonsCount++] = operand;
						encodedStartingButtons[encodedStartingButtonsCount++] = operand;
						i += 3;
					}

					break;
			}
		}

		// Slice encoded buttons span to the length of the button count
		encodedButtons = encodedButtons.Slice(0, encodedButtonsCount);

		encodedButtons.Sort();

		// Index indicates whether we already microwaved a number previously or not (used as an early return condition)
		Span<bool> microwavedNumbers = stackalloc bool[10_000];
		var sumOfMicrowavedNumbers = 0;


		for (var i = 0; i < encodedStartingButtonsCount; i++)
		{
			var firstLevelTransformer = encodedStartingButtons[i];
			var firstLevel = ApplyTransformer(0, firstLevelTransformer);
			Debug.WriteLine("First transformer: {0}, 0 => {1}", Debug_DescribeTransformer(firstLevelTransformer), firstLevel);
			Debug.Indent();

			if (!AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, firstLevel))
			{
				continue;
			}

			// As the encoded buttons are sorted by type foremost... exclude the (assumed) singular backspace transformer on second level
			for (var j = 0; j < encodedButtonsCount - 1; j++)
			{
				var secondLevelTransformer = encodedButtons[j];
				var secondLevel = ApplyTransformer(firstLevel, secondLevelTransformer);
				Debug.WriteLine("Second transformer: {0}, {1} => {2}", Debug_DescribeTransformer(secondLevelTransformer), firstLevel, secondLevel);
				Debug.Indent();

				if (!AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, secondLevel))
				{
					continue;
				}

				// This is mainly where the solution differentiates with part 1, the third level transformer has been replaced by a recursive nth-level transformer
				ApplyNthLevelTransformer(ref encodedButtons, ref microwavedNumbers, secondLevel);

				Debug.Unindent();
			}

			Debug.Unindent();
		}

		return sumOfMicrowavedNumbers;

		void ApplyNthLevelTransformer(scoped ref Span<int> encodedButtons, scoped ref Span<bool> microwavedNumbers, int previousLevel)
		{
			Debug.Indent();

			for (var k = 0; k < encodedButtons.Length; k++)
			{
				var nthLevelTransformer = encodedButtons[k];
				var nthLevel = ApplyTransformer(previousLevel, nthLevelTransformer);
				Debug.WriteLine("Nth transformer: {0}, {1} => {2}", Debug_DescribeTransformer(nthLevelTransformer), previousLevel, nthLevel);

				// If the level exceeds 4 digits (thus >9999), abort continued evaluation of subgraph
				if (nthLevel > 9999)
				{
					continue;
				}

				// Try adding to already microwaved (visited) numbers, if we have already visited it before, abort continued evaluation of the subgraph
				if (!AddIfMissing(ref microwavedNumbers, ref sumOfMicrowavedNumbers, nthLevel))
				{
					continue;
				}

				// Invoke next level of the recursive transformer
				ApplyNthLevelTransformer(ref encodedButtons, ref microwavedNumbers, nthLevel);
			}

			Debug.Unindent();
		}
	}

	private static int ApplyTransformer(int value, int encodedTransformer)
	{
		var transformerType = (encodedTransformer >> 28) & 0b111;
		return transformerType switch
		{
			0 => value * 10 + (encodedTransformer & 0b1111),
			1 => value * (encodedTransformer & 0b1111),
			2 => value / (encodedTransformer & 0b1111),
			3 => SubstitutionTransformer(value, encodedTransformer & 0b1111, (encodedTransformer >> 4) & 0b1111),
			4 => OctalTransformer(value),
			5 => value / 10,
			_ => throw new ArgumentOutOfRangeException()
		};
	}

	/// <remarks>
	/// Implementation is slightly based upon the octal transformer implementation.
	/// Essentially rebuilds a new number by constantly taking the modulo of 10 and re-adding it to a new variable,
	/// The module value is replaced with the target operand value matches the source operand
	/// </remarks>
	/// <param name="value">the number on which to apply the transformer</param>
	/// <param name="operand1">digit that has to be substituted</param>
	/// <param name="operand2">substitute value for the value in operand1</param>
	private static int SubstitutionTransformer(int value, int operand1, int operand2)
	{
		var newValue = 0;

		var multiplier = 1;
		do
		{
			var modulo = value % 10;

			newValue += (modulo == operand1 ? operand2 : modulo) * multiplier;
			multiplier *= 10;
			value /= 10;
		} while (value > 0);

		return newValue;
	}

	private static int OctalTransformer(int value)
	{
		var newValue = 0;

		var multiplier = 1;
		while (value > 0)
		{
			newValue += (value % 8) * multiplier;
			multiplier *= 10;
			value /= 8;
		}

		return newValue;
	}

	private static bool AddIfMissing(scoped ref Span<bool> microwavedNumbers, ref int sumOfMicrowavedNumbers, int value)
	{
		if (microwavedNumbers[value])
		{
			return false;
		}

		microwavedNumbers[value] = true;
		sumOfMicrowavedNumbers += value;
		return true;
	}

	private static string Debug_DescribeTransformer(int encodedTransformer)
	{
		var transformerType = (encodedTransformer >> 28) & 0b111;
		return transformerType switch
		{
			0 => $"Static Number button {encodedTransformer & 0b1111}",
			1 => $"* {encodedTransformer & 0b1111}",
			2 => $"/ {encodedTransformer & 0b1111}",
			3 => $"Substitution transformer {encodedTransformer & 0b1111} -> {(encodedTransformer >> 4) & 0b1111}",
			4 => "To Octal",
			5 => "Backspace",
			_ => throw new ArgumentOutOfRangeException()
		};
	}
}