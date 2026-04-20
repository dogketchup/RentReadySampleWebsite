using Godot;
using System;
public class Visualizer3D : Spatial
{
	[Export] public Material BoxMaterial;
	[Export] public Material ContainerMaterial;
	[Export] public Material PlateMaterial; 
	[Export] public Material PreviewMaterial; // A semi-transparent "ghost" material
	private MeshInstance _previewInstance;


// Add these variables to remember the old container and plate
	private MeshInstance _containerInstance;
	private MeshInstance _plateInstance;
	
private StorageManager3D _storageManager;

public override void _Ready()
{
	// Initialize it here instead!
	_storageManager = GetNode<StorageManager3D>("../StorageManager3D");
}

	public void DrawContainerBounds(Vector3 currentLimit)
	{
		// Create a wireframe or translucent box representing the storage unit
		var containerMesh = new CubeMesh { Size = currentLimit };
		var containerInstance = new MeshInstance 
		{ 
			Mesh = containerMesh,
			MaterialOverride = ContainerMaterial,
			// Translation replaces Position in Godot 3's 3D environment
			Translation = currentLimit / 2 
		};
		AddChild(containerInstance);
	}

	public void RenderPackedItem(AABB itemBounds)
	{
		var itemMesh = new CubeMesh { Size = itemBounds.Size };
		var itemInstance = new MeshInstance 
		{ 
			Mesh = itemMesh,
			MaterialOverride = BoxMaterial,
			// AABB Position is the corner, Spatial Translation is the center
			Translation = itemBounds.Position + (itemBounds.Size / 2)
		};
		AddChild(itemInstance);
	}
	
	public void ClearVisuals()
{
	// Loop through all generated mesh children and delete them
	foreach (Node child in GetChildren())
	{
		child.QueueFree();
	}
}
public void DrawContainerBounds(Vector3 currentLimit, int iteration, int plates)
{
	float xOffset = _storageManager.GetPlateOffset();

	// If it's a brand new plate (iteration 0), we don't delete the old ones
	// so we can see the full history side-by-side.
	
	// Create Mesh for the Floor
	var plateMesh = new CubeMesh { Size = new Vector3(currentLimit.x, 0.5f, currentLimit.z) };
	var plateInstance = new MeshInstance 
	{ 
		Mesh = plateMesh,
		MaterialOverride = PlateMaterial,
		// Center the mesh at the current offset
		Translation = new Vector3(xOffset + (currentLimit.x / 2), -0.25f, currentLimit.z / 2) 
	};
	AddChild(plateInstance);
	
	// Create Mesh for the Ghost Container
	var containerMesh = new CubeMesh { Size = currentLimit };
	var containerInstance = new MeshInstance 
	{ 
		Mesh = containerMesh,
		MaterialOverride = ContainerMaterial,
		Translation = new Vector3(xOffset + (currentLimit.x / 2), currentLimit.y / 2, currentLimit.z / 2) 
	};
	AddChild(containerInstance);
}
	
	

	public void DrawPreview(Vector3 size, Vector3 position)
	{
		// Don't draw if size is zero to avoid mesh errors
		if (size.x <= 0 || size.y <= 0 || size.z <= 0) 
		{
			if (_previewInstance != null) _previewInstance.Visible = false;
			return;
		}

		// Create the preview mesh if it doesn't exist yet
		if (_previewInstance == null)
		{
			_previewInstance = new MeshInstance();
			_previewInstance.Mesh = new CubeMesh();
			_previewInstance.MaterialOverride = PreviewMaterial;
			AddChild(_previewInstance);
		}

		_previewInstance.Visible = true;
		
		// Update the size and position of the preview
		var mesh = (CubeMesh)_previewInstance.Mesh;
		mesh.Size = size;
		_previewInstance.Translation = position + (size / 2);
	}
	
	
}
