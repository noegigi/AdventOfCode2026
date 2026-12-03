namespace AdventOfCode2026.Benchmarks.SourceGenerators.Contexts;

internal sealed class BenchmarkPuzzleInfo(
	string groupKey,
	string username,
	string fullyQualifiedPuzzleTypeName,
	string firstPartReturnType,
	string secondPartReturnType)
{
	public readonly string GroupKey = groupKey;
	public readonly string Username = username;
	public readonly string FullyQualifiedPuzzleTypeName = fullyQualifiedPuzzleTypeName;

	public readonly string FirstPartReturnType = firstPartReturnType;
	public readonly string SecondPartReturnType = secondPartReturnType;
}