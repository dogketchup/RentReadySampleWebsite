using Godot;
using System.Collections.Generic;
using System.Linq;

public class StorageManager3D : Spatial
{
	
	// Add these near your other variables at the top
	public List<int> BoxesPerPlate { get; private set; } = new List<int> { 0 }; 
	public int TotalBoxesAllTime { get; private set; } = 0;
	// Define signals so the UI and Visualizer know when things happen
	[Signal] public delegate void ItemPacked(AABB itemBounds);
	[Signal] public delegate void ContainerUpdated(Vector3 newLimit, int iteration, int plates);

	[Export] public Vector3 BaseContainerSize = new Vector3(10, 10, 10);
	[Export] public int MaxExpansions = 3;
	[Export] public Vector3 ExpansionStep = new Vector3(2, 2, 2); // Grows by 2 units each tier

	
	public int CurrentIteration { get; private set; } = 0;
	public int TotalPlates { get; private set; } = 1;
	private float _totalWidthOffset = 0f;
	private const float PLATE_SPACING = 2.0f; // Gap between containers
	
	private List<AABB> _packedItems = new List<AABB>();
private List<Vector3> _candidatePoints = new List<Vector3> { Vector3.Zero };

	public override void _Ready()
	{
		// Emit initial container size on startup
		EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
	}
	
	
	public Vector3 GetNextInsertPosition(Vector3 incomingSize)
	{
		if (incomingSize == Vector3.Zero) return Vector3.Zero;
		Vector3 activeLimit = GetActiveContainerLimit();
		List<Vector3> orientations = GetPossibleOrientations(incomingSize);

		foreach (Vector3 point in _candidatePoints)
		{
			foreach (Vector3 size in orientations)
			{
				if (IsValidPlacement(point, size, activeLimit)) return point;
			}
		}

		return new Vector3(-1, -1, -1);
	}
	private List<Vector3> GetPossibleOrientations(Vector3 size)
	{
		// Return all 6 permutations of X, Y, and Z (representing 90-degree rotations)
		return new List<Vector3>
		{
			new Vector3(size.x, size.y, size.z),
			new Vector3(size.x, size.z, size.y),
			new Vector3(size.y, size.x, size.z),
			new Vector3(size.y, size.z, size.x),
			new Vector3(size.z, size.x, size.y),
			new Vector3(size.z, size.y, size.x)
		};
	}
public void AddFurniture(Vector3 size)
{
	// Calculate the absolute max limit this container can reach
	// (Base size + max possible expansions)
	Vector3 absoluteMaxLimit = BaseContainerSize + (ExpansionStep * MaxExpansions);
	
	// Check all 6 rotations to see if ANY orientation fits the max box
	bool physicallyPossible = false;
	foreach (Vector3 rotatedSize in GetPossibleOrientations(size))
	{
		if (rotatedSize.x <= absoluteMaxLimit.x && 
			rotatedSize.y <= absoluteMaxLimit.y && 
			rotatedSize.z <= absoluteMaxLimit.z)
		{
			physicallyPossible = true;
			break;
		}
	}

	if (!physicallyPossible)
	{
		GD.PrintErr($"Item {size} is too large for any container tier!");
		// Update UI status here to warn the user if needed
		return; 
	}

	// Only if it's physically possible do we try to stack it
	if (!TryStackItem(size))
	{
		HandleOverflow(size);
	}
}
	
	private bool IsValidPlacement(Vector3 point, Vector3 size, Vector3 limit)
	{
		// A. Does it breach the container limits?
		if (point.x + size.x > limit.x || point.y + size.y > limit.y || point.z + size.z > limit.z)
		{
			return false;
		}

		// B. Create a slightly shrunken test box (epsilon) so boxes that are merely touching 
		//    edges don't falsely register as intersecting.
		float epsilon = 0.01f;
		Vector3 testPos = point + new Vector3(epsilon, epsilon, epsilon);
		Vector3 testSize = size - new Vector3(epsilon * 2f, epsilon * 2f, epsilon * 2f);
		AABB testAabb = new AABB(testPos, testSize);

		// C. Check against the history of EVERY box we've packed so far
		foreach (AABB packed in _packedItems)
		{
			if (testAabb.Intersects(packed)) return false; // Collision detected!
		}

		return true; // The spot is completely empty!
	}
	private bool TryStackItem(Vector3 originalSize)
	{
		Vector3 activeLimit = GetActiveContainerLimit();
		List<Vector3> orientations = GetPossibleOrientations(originalSize);

		// Sort candidate points: prioritize lowest Y (gravity), then furthest back Z, then furthest left X
		_candidatePoints = _candidatePoints
			.OrderBy(p => p.y)
			.ThenBy(p => p.z)
			.ThenBy(p => p.x)
			.ToList();

		// Search through every known corner for a spot that fits
		foreach (Vector3 point in _candidatePoints)
		{
			foreach (Vector3 size in orientations)
			{
				if (IsValidPlacement(point, size, activeLimit))
				{
					return PlaceItem(point, size);
				}
			}
		}

		// If no orientation fits at any candidate point, trigger overflow
		return false;
	}

private bool PlaceItem(Vector3 point, Vector3 size)
	{
		AABB newItemAabb = new AABB(point, size);
		_packedItems.Add(newItemAabb);
		
		// Add new points right, up, and forward from this new box
		_candidatePoints.Add(point + new Vector3(size.x, 0, 0));
		_candidatePoints.Add(point + new Vector3(0, size.y, 0));
		_candidatePoints.Add(point + new Vector3(0, 0, size.z));

		BoxesPerPlate[TotalPlates - 1]++;
		TotalBoxesAllTime++;

		EmitSignal(nameof(ItemPacked), newItemAabb);
		return true;
	}
private void HandleOverflow(Vector3 size)
{
	if (CurrentIteration < MaxExpansions)
	{
		CurrentIteration++;
		EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
		// Try to add it again now that the ghost box is bigger
		AddFurniture(size); 
	}
	else
	{
		// 1. Move the offset to the next plate position
		Vector3 previousMaxLimit = GetActiveContainerLimit();
		_totalWidthOffset += previousMaxLimit.x + 2.0f; // Add spacing

		// 2. Reset plate-specific counters
		TotalPlates++;
		CurrentIteration = 0;
		
		// 3. CRITICAL: Clear and set the NEW starting point for this specific plate
		_candidatePoints.Clear();
		Vector3 newPlateStart = new Vector3(_totalWidthOffset, 0, 0);
		_candidatePoints.Add(newPlateStart);
		
		BoxesPerPlate.Add(0);
		_totalWidthOffset += previousMaxLimit.x + 2.0f;

		// 4. Update the Visualizer so it draws the NEW floor at the NEW offset
		EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
		
		// 5. Place the furniture on the brand new floor
		// We call TryStackItem directly to avoid an infinite HandleOverflow loop
		if (!TryStackItem(size))
		{
			GD.PrintErr("Box is too big for even a fresh container!");
		}
	}
}

public Vector3 GetActiveContainerLimit()
{
	// Math: Base + (Step * CurrentIteration)
	// Example: 10 + (2 * 0) = 10 on a fresh plate.
	return BaseContainerSize + (ExpansionStep * CurrentIteration);
}

public float GetPlateOffset()
	{
		return _totalWidthOffset;
	}
}
