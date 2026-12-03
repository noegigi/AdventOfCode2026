using AdventOfCode2026.Common;

namespace AdventOfCode2026.Console;

public record struct ActivatorRecord(string Name, object ActivatedPuzzle)
{
	public readonly object SolvePart1(Input input)
	{
		return ActivatedPuzzle
		.GetType()
		.GetMethod(nameof(IHappyPuzzle<,>.SolvePart1))?
		.Invoke(ActivatedPuzzle, [input]) ?? throw new InvalidOperationException();
	}

	public readonly object SolvePart2(Input input)
	{
		return ActivatedPuzzle
		.GetType()
		.GetMethod(nameof(IHappyPuzzle<,>.SolvePart2))?
		.Invoke(ActivatedPuzzle, [input]) ?? throw new InvalidOperationException();
	}
}