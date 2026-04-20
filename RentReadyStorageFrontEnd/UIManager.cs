using Godot;
using System;

public class UIManager : Panel
{
	// UI References
	private SpinBox _widthBox;
	private SpinBox _heightBox;
	private SpinBox _depthBox;
	private Label _statusLabel;
	private Button _spawnButton;

	// Node References
	private StorageManager3D _storageManager;
	private Visualizer3D _visualizer;

	public override void _Ready()
	{
		_widthBox = GetNode<SpinBox>("VBox/WidthBox");
		_heightBox = GetNode<SpinBox>("VBox/HeightBox");
		_depthBox = GetNode<SpinBox>("VBox/DepthBox");
		_statusLabel = GetNode<Label>("VBox/StatusLabel");
		_spawnButton = GetNode<Button>("VBox/SpawnButton");

		_storageManager = GetNode<StorageManager3D>("../../StorageManager3D");
		_visualizer = GetNode<Visualizer3D>("../../Visualizer3D");

		_spawnButton.Connect("pressed", this, nameof(OnSpawnButtonPressed));

		// Connect the SpinBoxes to trigger the preview on every click/type
		_widthBox.Connect("value_changed", this, nameof(OnSpinBoxValueChanged));
		_heightBox.Connect("value_changed", this, nameof(OnSpinBoxValueChanged));
		_depthBox.Connect("value_changed", this, nameof(OnSpinBoxValueChanged));

		_storageManager.Connect("ItemPacked", _visualizer, nameof(Visualizer3D.RenderPackedItem));
		_storageManager.Connect("ItemPacked", this, nameof(OnItemPacked));
		_storageManager.Connect("ContainerUpdated", this, nameof(OnContainerUpdated));
		_storageManager.Connect("ContainerUpdated", _visualizer, nameof(Visualizer3D.DrawContainerBounds));
		
		
		// ... [Your existing GetNode lines] ...
		// ... [Your existing Connect lines] ...

		// Add this at the very end of _Ready()
		// Manually draw the initial state now that we know the wires are connected
		Vector3 initialLimit = _storageManager.GetActiveContainerLimit();
		_visualizer.DrawContainerBounds(initialLimit, _storageManager.CurrentIteration, _storageManager.TotalPlates);
	}
private void OnSpinBoxValueChanged(float value)
	{
		float w = (float)_widthBox.Value;
		float h = (float)_heightBox.Value;
		float d = (float)_depthBox.Value;

		Vector3 previewSize = new Vector3(w, h, d);
		Vector3 nextPosition = _storageManager.GetNextInsertPosition(previewSize); 

		// --- NEW: Check if the position is invalid
		if (nextPosition.y < 0) 
		{
			// If you have a method to hide/clear the preview, call it here!
			// E.g., _visualizer.ClearPreview();
			
			// If you don't have a ClearPreview method, just move it far away:
			_visualizer.DrawPreview(Vector3.Zero, new Vector3(0, -100, 0)); 
		}
		else
		{
			// Position is valid, draw it normally
			_visualizer.DrawPreview(previewSize, nextPosition);
		}
	}

	private void OnSpawnButtonPressed()
	{
		float w = (float)_widthBox.Value;
		float h = (float)_heightBox.Value;
		float d = (float)_depthBox.Value;

		Vector3 itemSize = new Vector3(w, h, d);
		_storageManager.AddFurniture(itemSize);
		
		// Update the preview immediately after placing so it jumps to the next empty spot
		OnSpinBoxValueChanged(0f); 
	}



	private void OnContainerUpdated(Vector3 newLimit, int iteration, int plates)
	{
		// Update the RentReady Quote label
		_statusLabel.Text = $"Plates needed: {plates} | Oversize Tier: {iteration}";
		
		// Optional: clear the 3D view if moving to a completely new plate
		if (iteration == 0 && plates > 1)
		{
			_visualizer.ClearVisuals();
		}
	}

	private void OnItemPacked(AABB itemBounds)
	{
		// You could add logic here to list out the items in a UI scroll box
		GD.Print("UI Confirms: Item visual dispatched.");
		UpdateStatusUI();
	}
	
	// --- NEW HELPER METHOD ---
	private void UpdateStatusUI()
	{
		int currentPlateIndex = _storageManager.TotalPlates - 1;
		int boxesOnCurrentPlate = _storageManager.BoxesPerPlate[currentPlateIndex];

		string historyText = "";
		if (_storageManager.TotalPlates > 1)
		{
			// Get the count from the PREVIOUS plate
			int boxesOnPrevPlate = _storageManager.BoxesPerPlate[currentPlateIndex - 1];
			historyText = $" | Prev Plate Box Count: {boxesOnPrevPlate}";
		}

		// Format: "Plates: 2 | Tier: 0 | Total Boxes: 15 | This Plate: 1 | Prev Plate Box Count: 14"
		_statusLabel.Text = $"Plates: {_storageManager.TotalPlates} | Tier: {_storageManager.CurrentIteration} | " +
							$"Total: {_storageManager.TotalBoxesAllTime} (This Plate: {boxesOnCurrentPlate}){historyText}";
	}
}
