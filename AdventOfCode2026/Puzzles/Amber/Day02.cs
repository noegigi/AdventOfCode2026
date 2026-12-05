using AdventOfCode2026.Common;

namespace AdventOfCode2026.Puzzles.Amber;

public class Day02 : HappyPuzzleBase<int>
{
	public override int SolvePart1(Input input)
	{
		var instructions = input.Text.AsSpan();

		var distanceTravelled = 0;
		foreach (var nextWaypoint in instructions)
		{
			var delta = nextWaypoint switch
			{
				'r' => 0,
				'o' => 1,
				'y' => 2,
				'g' => 3,
				'b' => 4,
				'v' => 5
			} - distanceTravelled % 6;

			if (delta <= 0)
			{
				delta += 6;
			}

			distanceTravelled += delta;
		}

		return distanceTravelled;
	}

	public override int SolvePart2(Input input)
	{
		var instructions = input.Text.AsSpan();

		// Do instruction counting so we can re-arrange the program into a form where the same instruction is repeated until exhausted, and we move on the next one
		// Order is r -> v -> b -> g -> y -> o
		// Reason for this order is that the transitioning to the next instruction will still yield the biggest jump in distance travelled.
		scoped Span<int> waypointCounts = stackalloc int[6];
		foreach (var nextWaypoint in instructions)
		{
			waypointCounts[nextWaypoint switch
			{
				'r' => 5,
				'o' => 0,
				'y' => 1,
				'g' => 2,
				'b' => 3,
				'v' => 4
			}] += 1;
		}

		var distanceTravelled = 0;
		var previousWaypointIndex = 5;

		AddDistance(ref waypointCounts, 5);
		AddDistance(ref waypointCounts, 4);
		AddDistance(ref waypointCounts, 3);
		AddDistance(ref waypointCounts, 2);
		AddDistance(ref waypointCounts, 1);
		AddDistance(ref waypointCounts, 0);

		return distanceTravelled;

		void AddDistance(ref Span<int> waypointCounts, int waypointIndex)
		{
			var waypointCount = waypointCounts[waypointIndex];
			if (waypointCount == 0)
			{
				return;
			}

			// Calculate offset when switching between waypoint types
			var delta = 6 - (previousWaypointIndex - waypointIndex);

			// Calculate distance traveled between waypoints of the same type
			distanceTravelled += (waypointCount - 1) * 6 + delta;
			previousWaypointIndex = waypointIndex;
		}
	}
}