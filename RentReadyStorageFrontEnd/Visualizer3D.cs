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
private ShaderMaterial _outlineMaterial;

public override void _Ready()
{

_storageManager = GetNode<StorageManager3D>("../StorageManager3D");

	// 1. Load the unified shader
	var shader = GD.Load<Shader>("res://BoxOutlineShader.shader");
	
	// 2. Create exactly ONE material
	ShaderMaterial mat = new ShaderMaterial();
	mat.Shader = shader;
	
	// 3. Set your parameters
	mat.SetShaderParam("box_color", new Color(0, 0.2f, 0.7f)); // Dark Blue
	mat.SetShaderParam("line_color", new Color(0, 0, 0));      // Deep black lines
	mat.SetShaderParam("line_thickness", 0.05f);               // Thickness

	// 4. Assign it to the base variable. NO NextPass needed!
	BoxMaterial = mat;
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
	// Inside Visualizer3D.cs
public void RenderPackedItem(AABB itemCoords)
{
	var itemMesh = new CubeMesh();
	itemMesh.Size = itemCoords.Size;

	var itemInstance = new MeshInstance();
	itemInstance.Mesh = itemMesh;

	// ----- NEW SHADER LOGIC -----
	// Duplicate the material so this specific box can have its own size parameters
	if (BoxMaterial is ShaderMaterial baseShaderMat)
	{
		var uniqueBoxMat = (ShaderMaterial)baseShaderMat.Duplicate();
		uniqueBoxMat.SetShaderParam("box_size", itemCoords.Size); // Send size to shader
		itemInstance.MaterialOverride = uniqueBoxMat;
	}
	else 
	{
		itemInstance.MaterialOverride = BoxMaterial;
	}
	// ----------------------------

	// Position in Godot 3 translates to the center of the mesh
	itemInstance.Translation = itemCoords.Position + (itemCoords.Size / 2);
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

	// If iteration > 0, we are GROWING an existing plate.
	// We must delete the old ghost so it doesn't look like overlapping boxes.
	if (iteration > 0) 
	{
		if (_containerInstance != null) _containerInstance.QueueFree();
		if (_plateInstance != null) _plateInstance.QueueFree();
	}
	// If iteration is 0, we simply DON'T QueueFree. 
	// This leaves the previous container where it is!

	// 1. Create the NEW Plate
	var plateMesh = new CubeMesh { Size = new Vector3(currentLimit.x, 0.5f, currentLimit.z) };
	_plateInstance = new MeshInstance { 
		Mesh = plateMesh, 
		MaterialOverride = PlateMaterial,
		Translation = new Vector3(xOffset + (currentLimit.x / 2), -0.25f, currentLimit.z / 2)
	};
	AddChild(_plateInstance);

	// 2. Create the NEW Ghost Container
	var containerMesh = new CubeMesh { Size = currentLimit };
	_containerInstance = new MeshInstance { 
		Mesh = containerMesh, 
		MaterialOverride = ContainerMaterial,
		Translation = new Vector3(xOffset + (currentLimit.x / 2), currentLimit.y / 2, currentLimit.z / 2)
	};
	AddChild(_containerInstance);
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
