using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day07 : HappyPuzzleBase<(int x, int y)>
{
	// Plan of attack
	// It is ASSUMED (based on the GraphViz representation), that the input contains multiple DAG (Directed Acyclic Graph), the subgraph starting with SHOVEL is only a small subset.
	// We can't use the node ids as in index due to it being up to 26^6, so no O(1) access.
	// Instead, we stackalloc an array with the following encoding:
	// 5 ints will be used to represent a directional edge, traversal of the array per edge will be done using += 5
	// The 1st int will be the numeric value of the nodeId
	// The 2nd int will represent the type (1 being node with known coordinate, 2 being node offset from other node, 3 being node at midway between 2 other nodes)
	// The 3rd, 4th and 5th int might or might not be filled in, depending on the previously defined type:
	//	1. Node with known coordinate
	//		3rd int will represent the x value of the coordinate
	//		4th int will represent the y value of the coordinate
	//		5th int is NOT used
	//	2. Node offset from other node
	//		3rd int will represent the id of the node from which it is offset
	//		4th int will represent the offset along the x-axis
	//		5th int will represent the offset along the y-axis
	//	3. Node at midway between 2 other nodes
	//		3rd int will represent the id of node 1
	//		4th int will represent the id of node 2
	//		5th int is NOT used
	public override (int x, int y) SolvePart1(Input input)
	{
		Span<int> edgeDescriptors = stackalloc int[input.Lines.Length * 5];

		Part1_ParseEdgeDescriptors(input.Lines, ref edgeDescriptors);

		const int shovelNodeId = ('S' - 'A') * 26 * 26 * 26 * 26 * 26 + ('H' - 'A') * 26 * 26 * 26 * 26 + ('O' - 'A') * 26 * 26 * 26 + ('V' - 'A') * 26 * 26 + ('E' - 'A') * 26 + ('L' - 'A');

		return Part1_TraverseGraph(ref edgeDescriptors, shovelNodeId);
	}

	private static void Part1_ParseEdgeDescriptors(string[] edgeDescriptorsText, scoped ref Span<int> edgeDescriptors)
	{
		var i = 0;
		foreach (var edgeDescriptorString in edgeDescriptorsText)
		{
			var edgeDescriptorSlice = edgeDescriptors.Slice(i, 5);
			Part1_ParseSingularEdge(edgeDescriptorString, ref edgeDescriptorSlice);
			i += 5;
		}
	}

	private static void Part1_ParseSingularEdge(string edgeDescriptorString, scoped ref Span<int> edgeDescriptor)
	{
		var i = 0;

		// Parse starting node id
		ParseNodeId(ref edgeDescriptor[0]);

		// Upon hitting a space, finalize node id, jump 4 indices further (skipping " is ")
		i += 4;

		// Check whether character is either 'a' (known coordinate), 'b' (between) or something else (offset)
		// Store type in edge descriptors and delegate to specialized parsers for the remaining part
		switch (edgeDescriptorString[i])
		{
			case 'a': // Known coordinate
				edgeDescriptor[1] = 1;
				i += 3;
				ParseKnownNodeCoordinate(ref edgeDescriptor[2], ref edgeDescriptor[3]);
				break;
			case 'b': // Midway between 2 nodes
				edgeDescriptor[1] = 3;
				i += 8;
				ParseNodeId(ref edgeDescriptor[2]);
				i += 5;
				ParseEndingNodeId(ref edgeDescriptor[3]);
				return;
			default: // Offset from node
				edgeDescriptor[1] = 2;
				ParseNodeOffset(ref edgeDescriptor[3], ref edgeDescriptor[4]);
				i += 6;
				ParseEndingNodeId(ref edgeDescriptor[2]);
				return;
		}

		return;

		void ParseNodeId(ref int target)
		{
			for (var c = edgeDescriptorString[i]; c != ' '; c = edgeDescriptorString[++i])
			{
				target = target * 26 + (c - 'A');
			}
		}

		void ParseEndingNodeId(ref int target)
		{
			for (; i < edgeDescriptorString.Length; i++)
			{
				var c = edgeDescriptorString[i];
				target = target * 26 + (c - 'A');
			}
		}

		void ParseKnownNodeCoordinate(scoped ref int x, scoped ref int y)
		{
			for (var c = edgeDescriptorString[i]; c != ','; c = edgeDescriptorString[++i])
			{
				x = x * 10 + (c - '0');
			}

			i++;

			for (; i < edgeDescriptorString.Length; i++)
			{
				var c = edgeDescriptorString[i];
				y = y * 10 + (c - '0');
			}
		}

		void ParseNodeOffset(scoped ref int x, scoped ref int y)
		{
			var shouldNegateX = edgeDescriptorString[i++] == '-';
			for (var c = edgeDescriptorString[i]; c != ','; c = edgeDescriptorString[++i])
			{
				x = x * 10 + (c - '0');
			}

			if (shouldNegateX)
			{
				x = -x;
			}

			i++;

			var shouldNegateY = edgeDescriptorString[i++] == '-';
			for (var c = edgeDescriptorString[i]; c != ' '; c = edgeDescriptorString[++i])
			{
				y = y * 10 + (c - '0');
			}

			if (shouldNegateY)
			{
				y = -y;
			}
		}
	}

	private static (int x, int y) Part1_TraverseGraph(ref Span<int> edgeDescriptors, int nodeId)
	{
		var i = 0;
		for (; i < edgeDescriptors.Length; i += 5)
		{
			if (edgeDescriptors[i] == nodeId)
			{
				break;
			}
		}

		Debug.Assert(i < edgeDescriptors.Length);

		switch (edgeDescriptors[i + 1])
		{
			case 1:
				return (edgeDescriptors[i + 2], edgeDescriptors[i + 3]);
			case 2:
				var referenceCoordinates = Part1_TraverseGraph(ref edgeDescriptors, edgeDescriptors[i + 2]);
				return (referenceCoordinates.x + edgeDescriptors[i + 3], referenceCoordinates.y + edgeDescriptors[i + 4]);
			case 3:
				var referenceCoordinate1 = Part1_TraverseGraph(ref edgeDescriptors, edgeDescriptors[i+2]);
				var referenceCoordinate2 = Part1_TraverseGraph(ref edgeDescriptors, edgeDescriptors[i+3]);
				return ((referenceCoordinate1.x + referenceCoordinate2.x) / 2, (referenceCoordinate1.y + referenceCoordinate2.y) / 2);
			default:
				throw new UnreachableException();
		}
	}

	public override (int x, int y) SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}

	[Conditional("DEBUG")]
	private static void ExportGraphviz(string[] edgeDescriptors)
	{
		Debug.WriteLine("digraph G {");
		Debug.Indent();

		foreach (var edgeDescriptor in edgeDescriptors)
		{
			if (edgeDescriptor.Contains("is at"))
			{
				continue;
			}

			var edgeDescriptorWordParts = edgeDescriptor.Split(' ');
			if (edgeDescriptor.Contains("is between"))
			{
				Debug.WriteLine($"{edgeDescriptorWordParts[0]} -> {edgeDescriptorWordParts[3]}");
				Debug.WriteLine($"{edgeDescriptorWordParts[0]} -> {edgeDescriptorWordParts[5]}");
			}
			else // "is"
			{
				Debug.WriteLine($"{edgeDescriptorWordParts[0]} -> {edgeDescriptorWordParts[4]}");
			}
		}

		Debug.Unindent();
		Debug.WriteLine('}');
	}
}