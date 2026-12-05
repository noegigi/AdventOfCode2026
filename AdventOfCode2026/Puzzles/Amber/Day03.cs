using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day03 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		var edgeLength = input.Lines.Length;

		scoped Span<bool> treeMap = stackalloc bool[edgeLength * edgeLength];
		var treeMapFillCursor = 0;

		foreach (var line in input.Lines)
		{
			foreach (var c in line)
			{
				treeMap[treeMapFillCursor++] = c == '#';
			}
		}

		// topleft corner = i
		// topright corner = i + current edge length - 1
		// bottomleft corner = i + (current edge length - 1) - current edge length
		// bottomright corner = i + current edge length - 1 + treemap edge length * current edge length

		// test all squares, reducing the edge length of the square on every pattern tests
		// so first test biggest square possible (just the corners of the tree map)
		// subsequently test the 4 possible squares. Eg (clockwise): (0, 0), (xMax - 1, 0), (xMax - 1, yMax - 1), (0, yMax - 1)
		// Shift the coords by 1 to the right until the x value of topright corner of square under test matches xMax
		// Subsequentially reset xOffset to 0, and add yOffset of 1 and repeat until the yOffset reaches yMax
		// Then reduce current edge length and repeat until current edge length matches 2

		var squareCount = 0;
		for (var currentEdgeLength = edgeLength; currentEdgeLength > 0; currentEdgeLength--)
		{
			var maxOffset = edgeLength - currentEdgeLength;
			var fixedXIndexOffset = currentEdgeLength;
			var fixedYIndexOffset = edgeLength * fixedXIndexOffset;
			var fixedXYIndexOffset = fixedXIndexOffset + fixedYIndexOffset;

			for (var yOffsetCartesian = 0; yOffsetCartesian < maxOffset; yOffsetCartesian++)
			{
				var intermediateCurrentEdgeOffsetY = edgeLength * yOffsetCartesian;

				for (var xOffsetCartesian = 0; xOffsetCartesian < maxOffset; xOffsetCartesian++)
				{
					if (treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY] && // topleft
					    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedXIndexOffset] && // topright
					    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedYIndexOffset] && // bottomleft
					    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedXYIndexOffset]) // bottomright
					{
						++squareCount;
					}
				}
			}
		}

		return squareCount;
	}

	public override int SolvePart2(Input input)
	{
		var edgeLength = input.Lines.Length;

		scoped Span<bool> treeMap = stackalloc bool[edgeLength * edgeLength];
		var treeMapFillCursor = 0;

		foreach (var line in input.Lines)
		{
			foreach (var c in line)
			{
				treeMap[treeMapFillCursor++] = c == '#';
			}
		}

		// topleft corner = i
		// topright corner = i + current edge length - 1
		// bottomleft corner = i + (current edge length - 1) - current edge length
		// bottomright corner = i + current edge length - 1 + treemap edge length * current edge length

		// test all squares, reducing the edge length of the square on every pattern tests
		// so first test biggest square possible (just the corners of the tree map)
		// subsequently test the 4 possible squares. Eg (clockwise): (0, 0), (xMax - 1, 0), (xMax - 1, yMax - 1), (0, yMax - 1)
		// Shift the coords by 1 to the right until the x value of topright corner of square under test matches xMax
		// Subsequentially reset xOffset to 0, and add yOffset of 1 and repeat until the yOffset reaches yMax
		// Then reduce current edge length and repeat until current edge length matches 2

		var squareCount = 0;
		for (var currentEdgeLength = edgeLength; currentEdgeLength > 0; currentEdgeLength--)
		{
			var maxOffset = edgeLength - currentEdgeLength;
			var fixedXIndexOffset = currentEdgeLength;
			var fixedYIndexOffset = edgeLength * fixedXIndexOffset;
			var fixedXYIndexOffset = fixedXIndexOffset + fixedYIndexOffset;

			// Calculate clockwise x or y rotation
			for (var rotationVariant = 0; rotationVariant < currentEdgeLength; rotationVariant++)
			{
				var rotationXOffset = rotationVariant;
				var rotationYOffset = edgeLength * rotationVariant;
				for (var yOffsetCartesian = 0; yOffsetCartesian < maxOffset; yOffsetCartesian++)
				{
					var intermediateCurrentEdgeOffsetY = edgeLength * yOffsetCartesian;

					for (var xOffsetCartesian = 0; xOffsetCartesian < maxOffset; xOffsetCartesian++)
					{
						if (treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + rotationXOffset] && // topleft, offset x for rotation positively
						    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedXIndexOffset + rotationYOffset] && // topright, offset y for rotation positively
						    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedYIndexOffset - rotationYOffset] && // bottomleft, offset y for rotation negatively
						    treeMap[xOffsetCartesian + intermediateCurrentEdgeOffsetY + fixedXYIndexOffset - rotationXOffset]) // bottomright, offset x for rotation negatively
						{
							++squareCount;
						}
					}
				}
			}
		}

		return squareCount;
	}
}