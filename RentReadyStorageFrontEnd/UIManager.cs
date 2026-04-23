using Godot;
using System;

public class UIManager : PanelContainer
{
	// UI References
	private SpinBox _widthBox;
	private SpinBox _heightBox;
	private SpinBox _depthBox;
	private Label _statusLabel;
	private Button _spawnButton;
	private Spatial _cameraPivot;

	// Node References
	private StorageManager3D _storageManager;
	private Visualizer3D _visualizer;
	
	private Button _btnSmall, _btnMedium, _btnLarge, _btnXL;
	
	private void SetSizeSmall() => ApplyPreset(2, 2, 3);
private void SetSizeMedium() => ApplyPreset(5, 5, 5);
private void SetSizeLarge() => ApplyPreset(8, 10, 8);

	public override void _Ready()
	{
		
		// Get your node references
	_storageManager = GetNode<StorageManager3D>("../../StorageManager3D");
	_visualizer = GetNode<Visualizer3D>("../../Visualizer3D");

	// Connect the Storage Manager's success signal directly to the Visualizer's render method
	//_storageManager.Connect("ItemPacked", _visualizer, nameof();
	
	if (!_storageManager.IsConnected("ItemPacked", this, nameof(Visualizer3D.RenderPackedItem)))
{
	_storageManager.Connect("ItemPacked", this, nameof(Visualizer3D.RenderPackedItem));
}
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
		
		_btnSmall = GetNode<Button>("VBox/PresetContainer/SmallBtn");
	_btnMedium = GetNode<Button>("VBox/PresetContainer/MediumBtn");
	_btnLarge = GetNode<Button>("VBox/PresetContainer/LargeBtn");


	// 2. Connect the signals
	_btnSmall.Connect("pressed", this, nameof(SetSizeSmall));
	_btnMedium.Connect("pressed", this, nameof(SetSizeMedium));
	_btnLarge.Connect("pressed", this, nameof(SetSizeLarge));

		
		
		// ... [Your existing GetNode lines] ...
		// ... [Your existing Connect lines] ...

		// Add this at the very end of _Ready()
		// Manually draw the initial state now that we know the wires are connected
		Vector3 initialLimit = _storageManager.GetActiveContainerLimit();
		_visualizer.DrawContainerBounds(initialLimit, _storageManager.CurrentIteration, _storageManager.TotalPlates);
		
		_cameraPivot = GetNode<Spatial>("../../CameraPivot");
		
		// Replace 'storageManager' with whatever variable you are connecting from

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
	// Update the UI labels
	_statusLabel.Text = $"Plates needed: {plates} | Oversize Tier: {iteration}";

	// 1. Get the current horizontal shift
	float xOffset = _storageManager.GetPlateOffset();

	// 2. Calculate the dynamic centerpoint
	Vector3 centerOfVolume = new Vector3(
		xOffset + (newLimit.x / 2.0f),
		newLimit.y / 2.0f,
		newLimit.z / 2.0f
	);

	// 3. Move the Pivot
	// Use "../../" to go: ControlPanel -> UI_Layer -> RentReady
// Use the cached variable instead of searching every time
	if (_cameraPivot != null)
	{
		_cameraPivot.Translation = centerOfVolume;
	}


	{
		GD.PrintErr("CameraPivot not found at ../../CameraPivot");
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
	
	private void ApplyPreset(float w, float h, float d)
{
	_widthBox.Value = w;
	_heightBox.Value = h;
	_depthBox.Value = d;
	
	// Manually trigger the preview update so the ghost box moves immediately
	OnSpinBoxValueChanged(0); 
}


}
