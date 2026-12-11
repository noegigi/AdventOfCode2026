using System.Diagnostics;
using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day06 : HappyPuzzleBase<int>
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
			ParseInstructionLine(ref nodeBuffer, instructionLine);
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

	public override int SolvePart2(Input input)
	{
		throw new NotImplementedException();
	}

	private static void ParseInstructionLine(scoped ref Span<int> nodeBuffer, string instructionLine)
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
}