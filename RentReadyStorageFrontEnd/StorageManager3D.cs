using Godot;
using System.Collections.Generic;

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
	
	public int CurrentIteration { get; private set; } = 0;
	public int TotalPlates { get; private set; } = 1;
	
	private List<AABB> _packedItems = new List<AABB>();
	private Vector3 _insertPosition = Vector3.Zero;
	private float _currentRowDepth = 0f;
	private float _currentLayerHeight = 0f;

	public override void _Ready()
	{
		// Emit initial container size on startup
		EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
	}
	
	public Vector3 GetNextInsertPosition()
	{
		return _insertPosition;
	}

	public void AddFurniture(Vector3 furnitureSize)
	{
		if (TryStackItem(furnitureSize))
		{
			GD.Print($"Item {furnitureSize} packed successfully.");
		}
		else
		{
			HandleOverflow(furnitureSize);
		}
	}

	private bool TryStackItem(Vector3 size)
	{
		Vector3 activeLimit = GetActiveContainerLimit();

		if (_insertPosition.x + size.x <= activeLimit.x) return PlaceItem(size);

		_insertPosition.x = 0;
		_insertPosition.z += _currentRowDepth;
		_currentRowDepth = 0; 

		if (_insertPosition.z + size.z <= activeLimit.z) return PlaceItem(size);

		_insertPosition.x = 0;
		_insertPosition.z = 0;
		_insertPosition.y += _currentLayerHeight;
		_currentLayerHeight = 0; 

		if (_insertPosition.y + size.y <= activeLimit.y) return PlaceItem(size);

		return false;
	}

	private bool PlaceItem(Vector3 size)
	{
		if (size.y > _currentLayerHeight) _currentLayerHeight = size.y;
		if (size.z > _currentRowDepth) _currentRowDepth = size.z;

		AABB newItemAabb = new AABB(_insertPosition, size);
		_packedItems.Add(newItemAabb);
		_insertPosition.x += size.x;
		
		BoxesPerPlate[TotalPlates - 1]++;
		TotalBoxesAllTime++;
		
		// Let the rest of the game know an item was placed
		EmitSignal(nameof(ItemPacked), newItemAabb);
		return true;
	}

	private void HandleOverflow(Vector3 size)
	{
		if (CurrentIteration < MaxExpansions)
		{
			CurrentIteration++;
			EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
			AddFurniture(size);
		}
		else
		{
			TotalPlates++;
			CurrentIteration = 0;
			_insertPosition = Vector3.Zero;
			_currentRowDepth = 0f;
			_currentLayerHeight = 0f;
			_packedItems.Clear(); 
			
			EmitSignal(nameof(ContainerUpdated), GetActiveContainerLimit(), CurrentIteration, TotalPlates);
			AddFurniture(size);
		}
	}

	// Change this from private to public
	public Vector3 GetActiveContainerLimit()
	{
		float expansionScale = 1.0f + (CurrentIteration * 0.2f); 
		return BaseContainerSize * expansionScale;
	}
}
