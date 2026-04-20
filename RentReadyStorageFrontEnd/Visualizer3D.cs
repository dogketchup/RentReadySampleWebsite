using Godot;
using System;
public class Visualizer3D : Spatial
{
	[Export] public Material BoxMaterial;
	[Export] public Material ContainerMaterial;
	[Export] public Material PlateMaterial; 

	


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
// Add these variables to remember the old container and plate
	private MeshInstance _containerInstance;
	private MeshInstance _plateInstance;

public void DrawContainerBounds(Vector3 currentLimit, int iteration, int plates)
	{
		// 1. DELETE THE OLD CONTAINER AND PLATE IF THEY EXIST
		if (_containerInstance != null)
		{
			_containerInstance.QueueFree();
		}
		if (_plateInstance != null)
		{
			_plateInstance.QueueFree();
		}

		// 2. DRAW THE NEW BASE PLATE
		float plateThickness = 0.5f; 
		var plateMesh = new CubeMesh { Size = new Vector3(currentLimit.x, plateThickness, currentLimit.z) };
		_plateInstance = new MeshInstance 
		{ 
			Mesh = plateMesh,
			MaterialOverride = PlateMaterial,
			Translation = new Vector3(currentLimit.x / 2, -plateThickness / 2, currentLimit.z / 2) 
		};
		AddChild(_plateInstance);

		// 3. DRAW THE NEW CONTAINER BOUNDS
		var containerMesh = new CubeMesh { Size = currentLimit };
		_containerInstance = new MeshInstance 
		{ 
			Mesh = containerMesh,
			MaterialOverride = ContainerMaterial,
			Translation = new Vector3(currentLimit.x / 2, currentLimit.y / 2, currentLimit.z / 2) 
		};
		AddChild(_containerInstance);
	}
	
	[Export] public Material PreviewMaterial; // A semi-transparent "ghost" material
	private MeshInstance _previewInstance;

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
