using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day06 : HappyPuzzleBase<int, (int x, int y)>
{
	// Plan of attack
	// Parse all instructions into continuous stackalloc-ed array
	// Encoding of the span will be the following:
	// We'll allocate 5 indices per node:
	//	index 0: amount of subsequentially listed connected node starting indices.
	//	indices 1-4: connected node ids (but multiplied by 5 so they will actually represent the starting index of the node information block)
	// Lookups happen in O(1)
	// When parsing the nodes, the links will be added to the array in a bidirectional manner
	// Eg 7-8 will result in being able to traverse 7 -> 8, as well as 8 -> 7
	//
	// Once all instructions have been parsed, search for the any corner. Do a BFS until we hit another corner
	// We'll actually hit corner 2 and 3 (the adjecent ones) as they're at the same distance of the original starting corner.
	// Once we have hit another corner, we keep the affected nodes at distance - 1 and distance from the original starting corner,
	// and starting doing a specialized BFS along the distance -1 and distance nodes until we hit the same distance we stopped at in the prior BFS.
	// The node that is at the same distance from both corners will be the center node.
	public override int SolvePart1(Input input)
	{
		// As we'll assign a continuous stackalloc'ed array, we need to do an assumption of how big the maximum nodeId is going to be
		const int assumedNodeCount = 2500;
		scoped Span<int> nodeBuffer = stackalloc int[5 * assumedNodeCount];

		foreach (var instructionLine in input.Lines)
		{
			// parse first node id, retain this one as well
			Part1_ParseInstructionLine(ref nodeBuffer, instructionLine);
		}

		// Search for any corner node
		var startingNodeBlockIndex = 5;

		for (; nodeBuffer[startingNodeBlockIndex] != 2; startingNodeBlockIndex += 5) { }

		// Prepare initial BFS starting from corner node
		scoped Span<bool> visitedNodes = stackalloc bool[assumedNodeCount];
		visitedNodes[startingNodeBlockIndex / 5] = true;

		scoped Span<int> currentWaveSearchBuffer = stackalloc int[50];
		currentWaveSearchBuffer[0] = startingNodeBlockIndex;
		var currentWaveSearchBufferLength = 1;

		scoped Span<int> nextWaveSearchBuffer = stackalloc int[50];
		var nextWaveSearchBufferLength = 0;

		var waveSearchIteration = 0;
		// Indicates whether the current BFS wave iteration is the last one
		var lastIteration = false;

		while (true)
		{
			for (var i = 0; i < currentWaveSearchBufferLength; i++)
			{
				// Get reference nodes for current node
				var currentNodeStartingIndex = currentWaveSearchBuffer[i];
				var currentNodeConnectionCount = nodeBuffer[currentNodeStartingIndex];

				var connectedNodeStartingIndices = nodeBuffer.Slice(currentNodeStartingIndex + 1, currentNodeConnectionCount);

				foreach (var connectedNodeStartingIndex in connectedNodeStartingIndices)
				{
					ref var didVisitConnectedNode = ref visitedNodes[connectedNodeStartingIndex / 5];

					if (didVisitConnectedNode)
					{
						continue;
					}

					didVisitConnectedNode = true;

					// Mark current BFS wave iteration as last one, used for preserving both current and next so we can rerun a specialized BFS between those 2 waves
					lastIteration |= nodeBuffer[connectedNodeStartingIndex] == 2;

					nextWaveSearchBuffer[nextWaveSearchBufferLength++] = connectedNodeStartingIndex;
				}
			}

			waveSearchIteration++;

			if (lastIteration)
			{
				break;
			}

			// Copy next wave buffer to current wave buffer to prepare for next wave/iteration of the BFS
			nextWaveSearchBuffer.Slice(0, nextWaveSearchBufferLength).CopyTo(currentWaveSearchBuffer);
			currentWaveSearchBufferLength = nextWaveSearchBufferLength;
			nextWaveSearchBufferLength = 0;
		}

		// Given that both current and next waveSearchBuffers will be frozen, slice them to correct length
		currentWaveSearchBuffer = currentWaveSearchBuffer.Slice(0, currentWaveSearchBufferLength);
		nextWaveSearchBuffer = nextWaveSearchBuffer.Slice(0, nextWaveSearchBufferLength);

		// nextWaveSearchBuffer will contain our actual center node, but we will have to figure out which node it is exactly by jumping between currentWaveSearchBuffer and nextWaveSearchBuffer;
		// starting at 1 of the 2 adjacent corner nodes in nextWaveSearchBuffer. So... first detect a corner node in nextWaveSearchBuffer, subsequentially find the connecting node in
		// currentWaveSearchBuffer and continueing in the other way. While jumping, we keep count of how many times we had to jump. Once our jump count matches with waveSearchIteration, we found our
		// center node.

		// Search for any corner node (will be adjacent to the initial starting corner node)
		var adjacentCornerNodeIndex = -1;

		for (var i = 0; i < nextWaveSearchBufferLength; i++)
		{
			adjacentCornerNodeIndex = nextWaveSearchBuffer[i];

			if (nodeBuffer[adjacentCornerNodeIndex] == 2)
			{
				break;
			}
		}

		Debug.Assert(adjacentCornerNodeIndex > -1);

		// Start specialized BFS/DFS (calling it a search algorithm might incorrect, as it's mainly intended as a traversal to specified depth algorithm)
		// This implementation is specialized in the sense that it's alternating between 2 search buffers; and it only ever has 1 legal node moving forward.
		var centerNodeIndex = adjacentCornerNodeIndex;
		var previousCenterNodeIndex = -1;
		ref var searchBuffer = ref currentWaveSearchBuffer;

		for (var i = 0; i < waveSearchIteration; i++)
		{
			// Get reference nodes for current node
			var currentNodeConnectionCount = nodeBuffer[centerNodeIndex];

			var connectedNodeStartingIndices = nodeBuffer.Slice(centerNodeIndex + 1, currentNodeConnectionCount);

			foreach (var connectedNodeStartingIndex in connectedNodeStartingIndices)
			{
				if (connectedNodeStartingIndex != previousCenterNodeIndex && searchBuffer.Contains(connectedNodeStartingIndex))
				{
					previousCenterNodeIndex = centerNodeIndex;
					centerNodeIndex = connectedNodeStartingIndex;
					break;
				}
			}

			if (i % 2 == 0)
			{
				searchBuffer = ref nextWaveSearchBuffer;
			}
			else
			{
				searchBuffer = ref currentWaveSearchBuffer;
			}
		}

		return centerNodeIndex / 5;
	}

	private static void Part1_ParseInstructionLine(scoped ref Span<int> nodeBuffer, string instructionLine)
	{
		var firstNodeStartingIndex = 0;
		var secondNodeStartingIndex = 0;

		for (var i = 0; i < instructionLine.Length; i++)
		{
			ref var target = ref firstNodeStartingIndex;

			for (; i < instructionLine.Length; i++)
			{
				var c = instructionLine[i];

				if (c >= '0' && c <= '9')
				{
					target = target * 10 + (c - '0');
				}
				else if (c == '-')
				{
					target *= 5;
					target = ref secondNodeStartingIndex;
				}
				else // this is the case for `,`
				{
					target *= 5;
					AddToNodeBuffer(ref nodeBuffer);

					// Reset secondNodeId to 0
					target = 0;
				}
			}
		}

		secondNodeStartingIndex *= 5;
		AddToNodeBuffer(ref nodeBuffer);
		return;

		void AddToNodeBuffer(scoped ref Span<int> nodeBuffer)
		{
			ref var firstNodeConnectionCount = ref nodeBuffer[firstNodeStartingIndex];
			var firstNodeIdConnectedNodeTargetIndex = firstNodeStartingIndex + ++firstNodeConnectionCount;
			Debug.Assert(firstNodeConnectionCount <= 4);

			nodeBuffer[firstNodeIdConnectedNodeTargetIndex] = secondNodeStartingIndex;

			ref var secondNodeConnectionCount = ref nodeBuffer[secondNodeStartingIndex];
			var secondNodeIdConnectedNodeTargetIndex = secondNodeStartingIndex + ++secondNodeConnectionCount;
			Debug.Assert(secondNodeConnectionCount <= 4);

			nodeBuffer[secondNodeIdConnectedNodeTargetIndex] = firstNodeStartingIndex;
		}
	}

	// Plan of attack
	// Parse all instructions into continuous stackalloc-ed array
	// Encoding of the span will be the following:
	// We'll allocate 5 indices per node:
	//	index 0: amount of subsequentially listed connected node starting indices.
	//	indices 1-4: connected node ids (but multiplied by 5 so they will actually represent the starting index of the node information block)
	// Lookups happen in O(1)
	// When parsing the nodes, the links will be added to the array in a bidirectional manner
	// Eg 7-8 will result in being able to traverse 7 -> 8, as well as 8 -> 7
	//
	// Once all nodes have been linked, we'll rebuild the grid using a first corner we stumble upon as (0,0) ~~and filling up a new square grid as we go~~.
	// Using a BFS, the wavesearch buffer 0 and 1 indices will be re-arranged to always prioritize the node with 2 or 3 connections (the one who has the least connections has to go first).
	// the same goes for last and second-to-last nodes in the wavesearch buffer (the one with the lowest connection has to go last)
	// Keep track of the index in the new aligned grid for nodes 1, 2, 3 and 2026. We'll know the coordinates in our own aligned as well as the target coordinates for nodes 1, 2 and 3.
	// These will help us calculate everything that's needed for the 2D affine transformation for node 2026.
	public override (int x, int y) SolvePart2(Input input)
	{
		// As we'll assign a continuous stackalloc'ed array, we need to do an assumption of how big the maximum nodeId is going to be
		const int assumedNodeCount = 2500;
		const int targetNodeId = 2026; // Change this if you want to run the sample.
		scoped Span<int> nodeBuffer = stackalloc int[5 * assumedNodeCount];
		var nodeCount = 0;

		foreach (var instructionLine in input.Lines)
		{
			// parse first node id, retain this one as well
			Part2_ParseInstructionLine(ref nodeBuffer, ref nodeCount, instructionLine);
		}

		// Search for any corner node
		var startingNodeBlockIndex = 5;
		for (; nodeBuffer[startingNodeBlockIndex] > 2; startingNodeBlockIndex += 5) { }

		// Determine edge length so we can align the grid using division and modulo operations.
		var squareEdgeLength = (int) Math.Sqrt(nodeCount);

		scoped Span<int> alignedNodeSquareGrid = stackalloc int[nodeCount];
		alignedNodeSquareGrid[0] = startingNodeBlockIndex;
		scoped Span<int> nodeIdToSquareGridLookupTable = stackalloc int[assumedNodeCount * 5];
		nodeIdToSquareGridLookupTable.Fill(-1);
		nodeIdToSquareGridLookupTable[startingNodeBlockIndex] = 0;
		// CheckAllWantedNodeCoordinatesAreKnown(ref nodeIdToSquareGridLookupTable); not needed yet as it will never be satisfied with just 1 known node

		scoped Span<int> currentWaveSearchBuffer = stackalloc int[50];
		currentWaveSearchBuffer[0] = nodeBuffer[startingNodeBlockIndex + 1];
		currentWaveSearchBuffer[1] = nodeBuffer[startingNodeBlockIndex + 2];
		var currentWaveSearchBufferLength = 2; // Known to be a corner node and thus has 2 known adjacent nodes

		scoped Span<int> nextWaveSearchBuffer = stackalloc int[50];
		var nextWaveSearchBufferLength = 0;

		scoped Span<int> knownAdjacentNodeIndices = stackalloc int[2];
		var knownAdjacentNodeIndicesLength = 0;

		while (currentWaveSearchBufferLength > 0)
		{
			for (var i = 0; i < currentWaveSearchBufferLength; i++)
			{
				// Get reference nodes for current node
				var currentNodeStartingIndex = currentWaveSearchBuffer[i];

				var currentNodeConnectionCount = nodeBuffer[currentNodeStartingIndex];
				var connectedNodeStartingIndices = nodeBuffer.Slice(currentNodeStartingIndex + 1, currentNodeConnectionCount);

				// Do logic to add to grid, do lookups based on nodeIdToSquareGridLookupTable to determine relative position

				foreach (var connectedNodeStartingIndex in connectedNodeStartingIndices)
				{
					var connectedNodeSquareGridIndex = nodeIdToSquareGridLookupTable[connectedNodeStartingIndex];
					if (connectedNodeSquareGridIndex > -1)
					{
						// Add to known adjacent nodes, used to determine the coordinate
						knownAdjacentNodeIndices[knownAdjacentNodeIndicesLength++] = connectedNodeSquareGridIndex;
						continue;
					}

					if (nextWaveSearchBuffer.Slice(0, nextWaveSearchBufferLength).Contains(connectedNodeStartingIndex))
					{
						continue;
					}

					nextWaveSearchBuffer[nextWaveSearchBufferLength++] = connectedNodeStartingIndex;
				}

				var currentNodeSquareGridIndex = DetermineSquareGridIndex(ref alignedNodeSquareGrid, ref knownAdjacentNodeIndices);
				Debug.Assert(alignedNodeSquareGrid[currentNodeSquareGridIndex] == 0);
				alignedNodeSquareGrid[currentNodeSquareGridIndex] = currentNodeStartingIndex;
				nodeIdToSquareGridLookupTable[currentNodeStartingIndex] = currentNodeSquareGridIndex;

				knownAdjacentNodeIndicesLength = 0;
			}

			if (CheckAllWantedNodeCoordinatesAreKnown(ref nodeIdToSquareGridLookupTable))
			{
				break;
			}

			// Copy next wave buffer to current wave buffer to prepare for next wave/iteration of the BFS
			nextWaveSearchBuffer.Slice(0, nextWaveSearchBufferLength).CopyTo(currentWaveSearchBuffer);
			currentWaveSearchBufferLength = nextWaveSearchBufferLength;
			nextWaveSearchBufferLength = 0;
		}

		// Now that the entire grid has been reconstructed...
		// We can transform (translate, rotate, and flip) our own known coordinate system to the target coordinate system.
		// This could be achieved using both 2D affine transformations AND transformations using barycentric weights using Barycentric Coordinate system transformation.

		// Below, I'll be using BaryCentric coordinates as that's easier to implement
		// This approach is also potentially faster too as 2D affine transformations are usually more performant when multiple points need to be transformed
		var node1SourceCoordinate = ConvertIndexToCoordinateValueTuple(nodeIdToSquareGridLookupTable[1 * 5]);
		var node2SourceCoordinate = ConvertIndexToCoordinateValueTuple(nodeIdToSquareGridLookupTable[2 * 5]);
		var node3SourceCoordinate = ConvertIndexToCoordinateValueTuple(nodeIdToSquareGridLookupTable[3 * 5]);
		var node2026SourceCoordinate = ConvertIndexToCoordinateValueTuple(nodeIdToSquareGridLookupTable[targetNodeId * 5]);

		// Calculate the weights using the source coordinates of 2 of the 3 known source coordinates (of which we also have the target coordinates) and the source coordinate of the 2026 node
		// We can form 3 different triangles, when using the 2026 node in all of them.
		// Those weights will serve as ratios when calculating the target coordinates of node 2026 using known target coordinates of nodes 1, 2 and 3.
		// The weights will be twice their actual area, but that doesn't matter as we are just interested in using those weights as relative ratios.
		// The weights can be negative if node2026 is outside the triangle formed, by nodes 1, 2 and 3. The combined weight should probably still be positive though.
		var weight1 = CalculateTriangularAreaDoubled(node2026SourceCoordinate, node2SourceCoordinate, node3SourceCoordinate); // area(p2026, p2, p3)
		var weight2 = CalculateTriangularAreaDoubled(node1SourceCoordinate, node2026SourceCoordinate, node3SourceCoordinate); // area(p1, p2026, p3)
		var weight3 = CalculateTriangularAreaDoubled(node1SourceCoordinate, node2SourceCoordinate, node2026SourceCoordinate); // area(p1, p2, p2026)
		var combinedWeight = weight1 + weight2 + weight3;
		Debug.Assert(combinedWeight > 0);

		// Below the known target coordinates of nodes 1, 2 and 3 for sample input
		/*var node1TargetCoordinate = (x: 11, y: 20);
		var node2TargetCoordinate = (x: 10, y: 22);
		var node3TargetCoordinate = (x: 12, y: 20);*/

		var node1TargetCoordinate = (x: 47, y: 30);
		var node2TargetCoordinate = (x: 29, y: 59);
		var node3TargetCoordinate = (x: 56, y: 35);

		// Calculate the transformed x and y values for node 2026
		var node2026TargetX = ((weight1 * node1TargetCoordinate.x) + (weight2 * node2TargetCoordinate.x) + (weight3 * node3TargetCoordinate.x)) / combinedWeight;
		var node2026TargetY = ((weight1 * node1TargetCoordinate.y) + (weight2 * node2TargetCoordinate.y) + (weight3 * node3TargetCoordinate.y)) / combinedWeight;

		return (node2026TargetX, node2026TargetY);

		int DetermineSquareGridIndex(ref Span<int> alignedNodeSquareGrid, ref Span<int> knownAdjacentNodeIndices)
		{
			Debug.Assert(knownAdjacentNodeIndicesLength is 1 or 2);

			if (knownAdjacentNodeIndicesLength == 2)
			{
				var knowAdjacentNodeIndex1 = knownAdjacentNodeIndices[0];
				var knowAdjacentNodeIndex2 = knownAdjacentNodeIndices[1];

				// As our XY is right-bottom aligned, pick the index to the right of the highest known adjacent index.
				return Math.Max(knowAdjacentNodeIndex1, knowAdjacentNodeIndex2) + 1;
			}

			// We only have 1 known adjacent index... which means our index should be at the edge as well.
			// If I'm not mistaken, this will only happen on either x=0 or y=0, because... as we're essentially flood filling starting from (0,0), the nodes at the other edges
			// (x=squareEdgeLength-1 or y=x=squareEdgeLength-1) will always have 2 known adjacent nodes
			var knownAdjacentNodeIndex = knownAdjacentNodeIndices[0];

			// Check whether known adjacent node is on y=0 or not
			// Additional checks due to special case where the known adjacent node is actually (0,0) as we don't want to override our node at (1,0)
			var provisionalNewIndex = knownAdjacentNodeIndex + 1;
			if (knownAdjacentNodeIndex / squareEdgeLength == 0 && (knownAdjacentNodeIndex > 0 || alignedNodeSquareGrid[provisionalNewIndex] == 0))
			{
				//Node is on y=0 + (either our adjacent node at (1,0) is not set yet... or we're already past that.
				return provisionalNewIndex;
			}

			// Node was at x=0 (or the node at (1,0) was already set previously).
			return knownAdjacentNodeIndex + squareEdgeLength;
		}

		bool CheckAllWantedNodeCoordinatesAreKnown(scoped ref Span<int> nodeIdToSquareGridLookupTable) => nodeIdToSquareGridLookupTable[1 * 5] > 0 &&
		                                                                                                  nodeIdToSquareGridLookupTable[2 * 5] > 0 &&
		                                                                                                  nodeIdToSquareGridLookupTable[3 * 5] > 0 &&
		                                                                                                  nodeIdToSquareGridLookupTable[targetNodeId * 5] > 0;

		(int x, int y) ConvertIndexToCoordinateValueTuple(int index)
		{
			return (index % squareEdgeLength, index / squareEdgeLength);
		}

		int CalculateTriangularAreaDoubled((int x, int y) coordinate1, (int x, int y) coordinate2, (int x, int y) coordinate3)
		{
			return (coordinate2.x - coordinate1.x) * (coordinate3.y - coordinate1.y)
			       - (coordinate2.y - coordinate1.y) * (coordinate3.x - coordinate1.x);
		}
	}

	private static void Part2_ParseInstructionLine(scoped ref Span<int> nodeBuffer, ref int nodeCount, string instructionLine)
	{
		var firstNodeStartingIndex = 0;
		var secondNodeStartingIndex = 0;

		for (var i = 0; i < instructionLine.Length; i++)
		{
			ref var target = ref firstNodeStartingIndex;

			for (; i < instructionLine.Length; i++)
			{
				var c = instructionLine[i];

				if (c >= '0' && c <= '9')
				{
					target = target * 10 + (c - '0');
				}
				else if (c == '-')
				{
					target *= 5;
					target = ref secondNodeStartingIndex;
				}
				else // this is the case for `,`
				{
					target *= 5;
					AddToNodeBuffer(ref nodeBuffer, ref nodeCount);

					// Reset secondNodeId to 0
					target = 0;
				}
			}
		}

		secondNodeStartingIndex *= 5;
		AddToNodeBuffer(ref nodeBuffer, ref nodeCount);
		return;

		void AddToNodeBuffer(scoped ref Span<int> nodeBuffer, ref int nodeCount)
		{
			ref var firstNodeConnectionCount = ref nodeBuffer[firstNodeStartingIndex];

			if (firstNodeConnectionCount == 0)
			{
				nodeCount++;
			}

			var firstNodeIdConnectedNodeTargetIndex = firstNodeStartingIndex + ++firstNodeConnectionCount;
			Debug.Assert(firstNodeConnectionCount <= 4);

			nodeBuffer[firstNodeIdConnectedNodeTargetIndex] = secondNodeStartingIndex;

			ref var secondNodeConnectionCount = ref nodeBuffer[secondNodeStartingIndex];

			if (secondNodeConnectionCount == 0)
			{
				nodeCount++;
			}

			var secondNodeIdConnectedNodeTargetIndex = secondNodeStartingIndex + ++secondNodeConnectionCount;
			Debug.Assert(secondNodeConnectionCount <= 4);

			nodeBuffer[secondNodeIdConnectedNodeTargetIndex] = firstNodeStartingIndex;
		}
	}
}