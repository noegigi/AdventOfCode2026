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

	// Okay... I'm not entirely certain whether this will work, but I'll at least try to jot down my train of thought to solve this.
	// The problem statement is in essence just a system of linear equations that need to be solved for a given point X.
	// Traversing the graph like we did in Part 1 won't work as we can't just traverse it in the directed way.
	// Furthermore, there's also a bunch of points whose coordinates won't be known, but will be eliminated by combining equations.
	// We'll try implementing Gauss-Jordan elimination (also just called Gaussian elimination)
	// However, in essence, we can't rely on any of the previously written code as we'll need to rewrite a bunch of equations.
	// - Node (eg: A) with known coordinate can still be represented as f(A) = (x, y)
	// - Node (eg: A) with offset from other node (eg: B) could have been represented as  f(A) = B + (x, y), but will be rewritten into A - B = (x, y)
	// - Node (eg: A) being between 2 other nodes (eg: B and C) could have be represented as f(A) = (B + C) / 2, but will be rewritten into 2A - B - C = (0, 0)
	// Idea is to write all equations into a big augmented matrix with 2 additional columns, representing the known x and y value constants
	// Okay, scratch that idea... this would require a stack-alloced array of over 700k items... which results in a stack overflow.

	// Maybe... we can attempt to solve this with hybrid approach of sequential propagation (propagating the nodes with known coordinates into the other ones to reduce the amount of linear equations)
	// and sparse matrix manipulations.

	// Okay, some time has passed and I've been thinking... we'll need a bunch of stackalloc-ed arrays to tackle this properly in a semi-decent way
	//  1. An int-span stackalloc'ed array that can be used as a reverse lookup-table during parsing. The value will be the base26-to-base10 converted nodeId (and thus an integer) and the index will
	// be the new nodeId in our system
	//	2. A stackalloc-ed array for the value tuple (int x, int y), which will represent the known coordinates for a given node, index is the new nodeId that was assigned in the prior lookup table.
	//	3. A stackalloc-ed array for the equations with just a simple offset. During the sequential propagation step... entries from this array could be removed and subsequentially entered into the
	//	prior table. Likewise, entries from the next array could be promoted to this array if the can be partially resolved. We'll reserve 6 indices per equation for this (2 for new node id,
	//	2 for the coefficients, and the 2 remaining ones for the known x and y offsets (but exact encoding will be figured out later)
	//	4. A stackalloc-ed array for the equations that are midway point-related. Similar to prior stackalloc-ed array, except 8 indices will be reserved instead of 6 (due to the existence of a third
	//	variable.

	public override (int x, int y) SolvePart2(Input input)
	{
		const int assumedUniqueNodeCount = 1_000;
		scoped Span<int> nodeIdIndexLookupTable = stackalloc int[assumedUniqueNodeCount];
		scoped Span<(float x, float y)> knownNodeCoordinates = stackalloc (float x, float y)[assumedUniqueNodeCount];
		scoped Span<float> linearOffsetEquations = stackalloc float[6 * 500];
		scoped Span<float> linearMidwayPointEquations = stackalloc float[6 * 500];

		// Insert X before parsing so we know that X will have internal nodeId 0
		nodeIdIndexLookupTable[0] = 'X' - 'A';

		Part2_ParseEdgeDescriptors(
			input.Lines,
			ref nodeIdIndexLookupTable,
			ref knownNodeCoordinates,
			ref linearOffsetEquations, out var linearOffsetEquationsCount,
			ref linearMidwayPointEquations, out var linearMidwayPointEquationsCount);

		Part2_SequentialForwardPropagation(
			ref knownNodeCoordinates,
			ref linearOffsetEquations, ref linearOffsetEquationsCount,
			ref linearMidwayPointEquations, ref linearMidwayPointEquationsCount);

		Part2_ExportForwardPropagatedGraphviz(
			nodeIdIndexLookupTable,
			knownNodeCoordinates,
			linearOffsetEquations.Slice(0, linearOffsetEquationsCount),
			linearMidwayPointEquations.Slice(0, linearMidwayPointEquationsCount));

		Span<int> uniqueUnsolved = stackalloc int[knownNodeCoordinates.Length];
		var uniqueUnsolvedCount = 0;

		for (var i = 0; i < knownNodeCoordinates.Length; i++)
		{
			var coords = knownNodeCoordinates[i];
			if (coords == (0, 0))
			{
				uniqueUnsolved[uniqueUnsolvedCount++] = i;
			}
		}

		uniqueUnsolved = uniqueUnsolved.Slice(0, uniqueUnsolvedCount);

		// unsolved variables + 2 columns for known x, y in equations
		var columns = uniqueUnsolvedCount + 2;
		// Given that we tried to reduce the amount of possible equations and constants as much as possible,
		// we only need to take those 2 types into account, constant equations can be omitted.
		var rows = linearOffsetEquationsCount / 6 + linearMidwayPointEquationsCount / 6;

		// This REALLLYYY feels like cheating, but ... my attempts at reducing the amount of equations worked *somewhat*, but not enough to reduce to an amount that would not let
		// stackalloc stack overflow... There's really no other (easy) way around to it that I can think of to do it allocation-free properly...
		// unless I could mayhaps try modeling it in a different way... and transform the algorithm for gaussian elimination to not operation on fully defined rows/columns but instead of small
		// slices... This would however make the algorithm even harder to understand and frankly... probably also slower due to constant need for lookups (if I'm not mistaken)
		// I can still explore this avenue, but I'd at least try solving this using the ArrayPool method... *forgive me for I might have sinned*

		// Edit: Nevermind... there were some off-by-1 issues in prior code that resulted in not enough forward propagation happening... and thus accidentally corrupting the input data for the solver.
		// var gaussianEliminationMatrix = ArrayPool<double>.Shared.Rent(columns * rows);
		scoped Span<float> gaussianEliminationMatrix = stackalloc float[columns * rows];

		// Filling up the matrix with all equations...
		var currentRowOffset = 0;
		for (var i = 0; i < linearOffsetEquationsCount; i += 6)
		{
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolved.IndexOf((int) linearOffsetEquations[i])] = linearOffsetEquations[i + 2];
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolved.IndexOf((int) linearOffsetEquations[i + 1])] = linearOffsetEquations[i + 3];
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolvedCount] = linearOffsetEquations[i + 4];
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolvedCount + 1] = linearOffsetEquations[i + 5];
			currentRowOffset += columns;
		}

		for (var i = 0; i < linearMidwayPointEquationsCount; i += 6)
		{
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolved.IndexOf((int) linearMidwayPointEquations[i])] = linearMidwayPointEquations[i + 3];
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolved.IndexOf((int) linearMidwayPointEquations[i + 1])] = linearMidwayPointEquations[i + 4];
			gaussianEliminationMatrix[currentRowOffset + uniqueUnsolved.IndexOf((int) linearMidwayPointEquations[i + 2])] = linearMidwayPointEquations[i + 5];
			currentRowOffset += columns;
		}

		// Start solving the gaussian elimination augmented matrix
		currentRowOffset = 0;

		for (var i = 0; i < uniqueUnsolvedCount; i+= 1)
		{
			// Step 1) Find a row with a non-zero coefficient into the current column
			var pivotRow = -1;

			for (var pivotIndex = i + currentRowOffset; pivotIndex < rows * columns; pivotIndex += columns)
			{
				if (Math.Abs(gaussianEliminationMatrix[pivotIndex]) > 0.000001d)
				{
					pivotRow = pivotIndex / columns;
					break;
				}
			}

			// Step 1b) The whole column is 0, which is essentially free, this probably won't really happen... but oh well... we'll see I guess...
			if (pivotRow == -1)
			{
				continue;
			}

			var pivotRowOffset = pivotRow * columns;

			// Step 2) Divide the pivot row so that the pivot element ends up being 1 (if it's not already)
			var pivotValue = gaussianEliminationMatrix[pivotRowOffset + i];
			if (Math.Abs(pivotValue - 1) > 0.000001d)
			{
				for (var j = pivotRowOffset; j < pivotRowOffset + columns; j++)
				{
					gaussianEliminationMatrix[j] /= pivotValue;
				}
			}

			// Step 3) Swap the current row and the pivot row (if they aren't one and the same)
			if (currentRowOffset != pivotRowOffset)
			{
				for (var j = 0; j < columns; j++)
				{
					var temp = gaussianEliminationMatrix[pivotRowOffset + j];
					gaussianEliminationMatrix[pivotRowOffset + j] = gaussianEliminationMatrix[currentRowOffset + j];
					gaussianEliminationMatrix[currentRowOffset + j] = temp;
				}
			}

			// Step 4) Eliminate the current variable from all other rows Row(other) - factor * Row(current)
			for (var rowOffset = 0; rowOffset < columns * rows; rowOffset += columns)
			{
				if (rowOffset == currentRowOffset)
				{
					continue;
				}

				var factor = gaussianEliminationMatrix[rowOffset + i];
				if (Math.Abs(factor) == 0)
				{
					continue;
				}

				for (var j = 0; j < columns; j++)
				{
					gaussianEliminationMatrix[rowOffset + j] -= factor * gaussianEliminationMatrix[currentRowOffset + j];
				}
			}

			currentRowOffset += columns;
		}

		var xNodeCoordinate = (x: gaussianEliminationMatrix[uniqueUnsolvedCount], y: gaussianEliminationMatrix[uniqueUnsolvedCount+1]);

		// ArrayPool<double>.Shared.Return(gaussianEliminationMatrix);

		return ((int) xNodeCoordinate.x, (int) xNodeCoordinate.y);
	}

	private static void Part2_ParseEdgeDescriptors(
		string[] edgeDescriptors,
		scoped ref Span<int> nodeIdIndexLookupTable,
		scoped ref Span<(float x, float y)> knownNodeCoordinates,
		scoped ref Span<float> linearOffsetEquations, out int linearOffsetEquationsCount,
		scoped ref Span<float> linearMidwayPointEquations, out int linearMidwayPointEquationsCount)
	{
		var nodeIdIndexLookupTableCount = 1; // starts at 1 because we prefilled the X nodeId
		linearOffsetEquationsCount = 0;
		linearMidwayPointEquationsCount = 0;
		foreach (var edgeDescriptor in edgeDescriptors)
		{
			var i = 0;
			var originalNodeIdA = ParseNodeId(edgeDescriptor, ref i);
			var normalizedNodeIdA = NormalizeNodeId(ref nodeIdIndexLookupTable, ref nodeIdIndexLookupTableCount, originalNodeIdA);

			i += 4;

			switch (edgeDescriptor[i])
			{
				// Known coordinate
				case 'a':
				{
					i += 3;
					ParseKnownNodeCoordinate(edgeDescriptor, ref i, out var x, out var y);
					knownNodeCoordinates[normalizedNodeIdA] = (x, y);
					break;
				}
				// Midway between 2 nodes
				// For "A is between B and C", that will be represented as "αA + βB + γC = (0, 0)" where α is 2 and β and γ are -1
				case 'b':
				{
					i += 8;
					var originalNodeIdB = ParseNodeId(edgeDescriptor, ref i);
					var normalizedNodeIdB = NormalizeNodeId(ref nodeIdIndexLookupTable, ref nodeIdIndexLookupTableCount, originalNodeIdB);
					i += 5;
					var originalNodeIdC = ParseEndingNodeId(edgeDescriptor, ref i);
					var normalizedNodeIdC = NormalizeNodeId(ref nodeIdIndexLookupTable, ref nodeIdIndexLookupTableCount, originalNodeIdC);

					var linearMidwayPointEquationsBaseOffset = linearMidwayPointEquationsCount;
					linearMidwayPointEquations[linearMidwayPointEquationsBaseOffset] = normalizedNodeIdA;
					linearMidwayPointEquations[++linearMidwayPointEquationsBaseOffset] = normalizedNodeIdB;
					linearMidwayPointEquations[++linearMidwayPointEquationsBaseOffset] = normalizedNodeIdC;
					linearMidwayPointEquations[++linearMidwayPointEquationsBaseOffset] = 2;
					linearMidwayPointEquations[++linearMidwayPointEquationsBaseOffset] = -1;
					linearMidwayPointEquations[++linearMidwayPointEquationsBaseOffset] = -1;
					linearMidwayPointEquationsCount += 6;
					break;
				}
				// Offset from node
				// For "A is (+x,+y) from B", that will be represented as "αA + βB = (x, y)" where α is 1 and β is -1
				default:
				{
					ParseNodeOffset(edgeDescriptor, ref i, out var x, out var y);
					i += 6;
					var originalNodeIdB = ParseEndingNodeId(edgeDescriptor, ref i);
					var normalizedNodeIdB = NormalizeNodeId(ref nodeIdIndexLookupTable, ref nodeIdIndexLookupTableCount, originalNodeIdB);

					var linearOffsetEquationsBaseOffset = linearOffsetEquationsCount;
					linearOffsetEquations[linearOffsetEquationsBaseOffset] = normalizedNodeIdA;
					linearOffsetEquations[++linearOffsetEquationsBaseOffset] = normalizedNodeIdB;
					linearOffsetEquations[++linearOffsetEquationsBaseOffset] = 1;
					linearOffsetEquations[++linearOffsetEquationsBaseOffset] = -1;
					linearOffsetEquations[++linearOffsetEquationsBaseOffset] = x;
					linearOffsetEquations[++linearOffsetEquationsBaseOffset] = y;

					linearOffsetEquationsCount += 6;

					break;
				}
			}
		}

		knownNodeCoordinates = knownNodeCoordinates.Slice(0, nodeIdIndexLookupTableCount);
		return;

		static int ParseEndingNodeId(string edgeDescriptor, ref int i)
		{
			var originalNodeId = 0;
			for (; i < edgeDescriptor.Length; i++)
			{
				var c = edgeDescriptor[i];
				originalNodeId = originalNodeId * 26 + (c - 'A');
			}

			return originalNodeId;
		}

		static int ParseNodeId(string edgeDescriptor, ref int i)
		{
			var originalNodeId = 0;
			var c = edgeDescriptor[i];
			do
			{
				originalNodeId = originalNodeId * 26 + (c - 'A');
				++i;
				c = edgeDescriptor[i];
			} while (c != ' ');

			return originalNodeId;
		}

		static int NormalizeNodeId(ref Span<int> nodeIdIndexLookupTable, ref int nodeIdIndexLookupTableCount, int newOriginalNodeId)
		{
			var normalizedNodeId = nodeIdIndexLookupTable.Slice(0, nodeIdIndexLookupTableCount).IndexOf(newOriginalNodeId);
			if (normalizedNodeId > -1)
			{
				return normalizedNodeId;
			}

			nodeIdIndexLookupTable[nodeIdIndexLookupTableCount] = newOriginalNodeId;
			return nodeIdIndexLookupTableCount++;
		}

		static void ParseKnownNodeCoordinate(string edgeDescriptor, ref int i, out int x, out int y)
		{
			x = 0;
			for (var c = edgeDescriptor[i]; c != ','; c = edgeDescriptor[++i])
			{
				x = x * 10 + (c - '0');
			}

			i++;

			y = 0;
			for (; i < edgeDescriptor.Length; i++)
			{
				var c = edgeDescriptor[i];
				y = y * 10 + (c - '0');
			}
		}

		static void ParseNodeOffset(string edgeDescriptor, ref int i, out int x, out int y)
		{
			x = 0;
			var shouldNegateX = edgeDescriptor[i++] == '-';
			for (var c = edgeDescriptor[i]; c != ','; c = edgeDescriptor[++i])
			{
				x = x * 10 + (c - '0');
			}

			if (shouldNegateX)
			{
				x = -x;
			}

			i++;

			y = 0;
			var shouldNegateY = edgeDescriptor[i++] == '-';
			for (var c = edgeDescriptor[i]; c != ' '; c = edgeDescriptor[++i])
			{
				y = y * 10 + (c - '0');
			}

			if (shouldNegateY)
			{
				y = -y;
			}
		}
	}

	// Attempt continuous forward propagation until no more equations can be solved/reduced
	private static void Part2_SequentialForwardPropagation(
		ref Span<(float x, float y)> knownNodeCoordinates,
		scoped ref Span<float> linearOffsetEquations, ref int linearOffsetEquationsCount,
		scoped ref Span<float> linearMidwayPointEquations, ref int linearMidwayPointEquationsCount)
	{
		bool didPropagateThisIteration;

		do
		{
			do
			{
				didPropagateThisIteration = false;

				// Attempt forward propagation for offset equations
				// For αA - βB = (x, y)
				for (var i = linearOffsetEquationsCount - 6; i >= 0; i -= 6)
				{
					ref var nodeACoordinate = ref knownNodeCoordinates[(int) linearOffsetEquations[i]];
					ref var nodeBCoordinate = ref knownNodeCoordinates[(int) linearOffsetEquations[i + 1]];

					// Check if nodeA has a known coordinate
					if (nodeACoordinate != (0, 0))
					{
						// Fill in known node and promote to known coordinate by resolving as "((x,y) - α * (Ax, Ay)) / β"
						nodeBCoordinate = (
							(linearOffsetEquations[i + 4] - linearOffsetEquations[i + 2] * nodeACoordinate.x) / linearOffsetEquations[i + 3],
							(linearOffsetEquations[i + 5] - linearOffsetEquations[i + 2] * nodeACoordinate.y) / linearOffsetEquations[i + 3]);
					}
					// Check if nodeB has a known coordinate
					else if (nodeBCoordinate != (0, 0))
					{
						// Fill in known node and promote to known coordinate by resolving as "((x,y) - β * (Bx, By)) / α"
						nodeACoordinate = (
							(linearOffsetEquations[i + 4] - linearOffsetEquations[i + 3] * nodeBCoordinate.x) / linearOffsetEquations[i + 2],
							(linearOffsetEquations[i + 5] - linearOffsetEquations[i + 3] * nodeBCoordinate.y) / linearOffsetEquations[i + 2]);
					}
					else
					{
						continue;
					}

					linearOffsetEquationsCount -= 6;
					linearOffsetEquations.Slice(linearOffsetEquationsCount, 6).CopyTo(linearOffsetEquations.Slice(i, 6));
					didPropagateThisIteration = true;

					Debug.WriteLine("Solved offset equation to known coordinate");
				}
			} while (didPropagateThisIteration);

			// Attempt forward propagation for midway point equations
			// For "αA + βB + γC = (0, 0)" where α is usually 2 and β and γ usually -1
 			for (var i = linearMidwayPointEquationsCount - 6; i >= 0; i -= 6)
			{
				ref var nodeACoordinate = ref knownNodeCoordinates[(int) linearMidwayPointEquations[i]];
				ref var nodeBCoordinate = ref knownNodeCoordinates[(int) linearMidwayPointEquations[i + 1]];
				ref var nodeCCoordinate = ref knownNodeCoordinates[(int) linearMidwayPointEquations[i + 2]];

				// Check if node A has known coordinate
				if (nodeACoordinate != (0, 0))
				{
					// Fill in known node and promote as offset equation like "βB + γC = (α * Ax, α * Ay)"
					var linearOffsetEquationBaseOffset = linearOffsetEquationsCount;
					linearOffsetEquations[linearOffsetEquationBaseOffset] = linearMidwayPointEquations[i + 1];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 1] = linearMidwayPointEquations[i + 2];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 2] = linearMidwayPointEquations[i + 4];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 3] = linearMidwayPointEquations[i + 5];

					var nodeACoefficient = linearMidwayPointEquations[i + 3];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 4] = -nodeACoordinate.x * nodeACoefficient;
					linearOffsetEquations[linearOffsetEquationBaseOffset + 5] = -nodeACoordinate.y * nodeACoefficient;
				}
				// Check if node B has known coordinate
				else if (nodeBCoordinate != (0, 0))
				{
					// Fill in known node and promote as offset equation like "αA + γC = (β * Bx, β * By)"
					var linearOffsetEquationBaseOffset = linearOffsetEquationsCount;
					linearOffsetEquations[linearOffsetEquationBaseOffset] = linearMidwayPointEquations[i];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 1] = linearMidwayPointEquations[i + 2];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 2] = linearMidwayPointEquations[i + 3];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 3] = linearMidwayPointEquations[i + 5];

					var nodeBCoefficient = linearMidwayPointEquations[i + 4];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 4] = -nodeBCoordinate.x * nodeBCoefficient;
					linearOffsetEquations[linearOffsetEquationBaseOffset + 5] = -nodeBCoordinate.y * nodeBCoefficient;
				}
				// Check if node C has known coordinate
				else if (nodeCCoordinate != (0, 0))
				{
					// Fill in known node C and promote as offset equation like "αA + βB + γC = (γ * Cx, γ * Cy)"
					var linearOffsetEquationBaseOffset = linearOffsetEquationsCount;
					linearOffsetEquations[linearOffsetEquationBaseOffset] = linearMidwayPointEquations[i];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 1] = linearMidwayPointEquations[i + 1];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 2] = linearMidwayPointEquations[i + 3];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 3] = linearMidwayPointEquations[i + 4];

					var nodeCCoefficient = linearMidwayPointEquations[i + 5];
					linearOffsetEquations[linearOffsetEquationBaseOffset + 4] = -nodeCCoordinate.x * nodeCCoefficient;
					linearOffsetEquations[linearOffsetEquationBaseOffset + 5] = -nodeCCoordinate.y * nodeCCoefficient;
				}
				else
				{
					continue;
				}

				linearOffsetEquationsCount += 6;
				linearMidwayPointEquationsCount -= 6;
				linearMidwayPointEquations.Slice(linearMidwayPointEquationsCount, 6).CopyTo(linearMidwayPointEquations.Slice(i,6));
				didPropagateThisIteration = true;

				Debug.WriteLine("Reduced midway point equation to offset equation");
			}
		} while (didPropagateThisIteration);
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

	[Conditional("DEBUG")]
	private static void ExportAsLinearEquations(string[] edgeDescriptors)
	{
		foreach (var edgeDescriptor in edgeDescriptors)
		{
			var edgeDescriptorWordParts = edgeDescriptor.Split(' ');
			if (edgeDescriptor.Contains("is at"))
			{
				Debug.WriteLine($"{edgeDescriptorWordParts[0]} = ({edgeDescriptorWordParts[3]})");
			}
			else if (edgeDescriptor.Contains("is between"))
			{
				Debug.WriteLine($"2 * {edgeDescriptorWordParts[0]} - {edgeDescriptorWordParts[3]} - {edgeDescriptorWordParts[5]} = (0,0)");
			}
			else
			{
				Debug.WriteLine($"{edgeDescriptorWordParts[0]} - {edgeDescriptorWordParts[4]} = ({edgeDescriptorWordParts[2]})");
			}
		}
	}

	[Conditional("DEBUG")]
	private void Part2_ExportForwardPropagatedGraphviz(
		Span<int> nodeIdIndexLookupTable,
		Span<(float x, float y)> knownNodeCoordinates,
		Span<float> linearOffsetEquations,
		Span<float> linearMidwayPointEquations)
	{
		Debug.WriteLine("digraph G {");
		Debug.Indent();

		for (var i = 0; i < linearOffsetEquations.Length; i += 6)
		{
			Debug.WriteLine($"{ConstructNameFromNormalizedId(ref nodeIdIndexLookupTable, (int) linearOffsetEquations[i])} -> {ConstructNameFromNormalizedId(ref nodeIdIndexLookupTable, (int) linearOffsetEquations[i + 1])}");
		}

		for (var i = 0; i < linearMidwayPointEquations.Length; i += 6)
		{
			var nodeAId = ConstructNameFromNormalizedId(ref nodeIdIndexLookupTable, (int) linearMidwayPointEquations[i]);
			Debug.WriteLine($"{nodeAId} -> {ConstructNameFromNormalizedId(ref nodeIdIndexLookupTable, (int) linearMidwayPointEquations[i + 1])}");
			Debug.WriteLine($"{nodeAId} -> {ConstructNameFromNormalizedId(ref nodeIdIndexLookupTable, (int) linearMidwayPointEquations[i + 2])}");
		}

		Debug.Unindent();
		Debug.WriteLine('}');
		return;

		static string ConstructNameFromNormalizedId(ref Span<int> nodeIdLookupTable, int normalizedNodeId)
		{
			var originalNodeId = nodeIdLookupTable[normalizedNodeId];
			scoped Span<char> originalNodeIdChars = stackalloc char[8];
			var originalNodeIdCharsOffset = originalNodeIdChars.Length;
			while (originalNodeId > 0)
			{
				var c = (char) ('A' + (originalNodeId % 26));
				originalNodeIdChars[--originalNodeIdCharsOffset] = c;
				originalNodeId /= 26;
			}

			return new string(originalNodeIdChars.Slice(originalNodeIdCharsOffset).ToArray());
		}
	}
}