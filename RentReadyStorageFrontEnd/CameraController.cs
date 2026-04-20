using Godot;
using System;

public class CameraController : Spatial
{
	[Export] public float Sensitivity = 0.5f;
	private bool _isDragging = false;

	public override void _UnhandledInput(InputEvent @event)
	{
		
		
		// Start dragging on Left Click
		if (@event is InputEventMouseButton mouseButton)
		{
			if (mouseButton.ButtonIndex == (int)ButtonList.Left)
			{
				_isDragging = mouseButton.Pressed;
				// Hide mouse while rotating for a "pro" feel
				Input.MouseMode = _isDragging ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
			}
				if (mouseButton.ButtonIndex == (int)ButtonList.WheelUp)
			GetChild<Camera>(0).Translation *= 0.9f; // Zoom In
		if (mouseButton.ButtonIndex == (int)ButtonList.WheelDown)
			GetChild<Camera>(0).Translation *= 1.1f; // Zoom Out
		}
	

		// Rotate the pivot based on mouse motion
		if (_isDragging && @event is InputEventMouseMotion mouseMotion)
		{
			// Vertical rotation (X axis)
			Vector3 rot = RotationDegrees;
			rot.x -= mouseMotion.Relative.y * Sensitivity;
			rot.x = Mathf.Clamp(rot.x, -80, 80); // Prevent flipping upside down

			// Horizontal rotation (Y axis)
			rot.y -= mouseMotion.Relative.x * Sensitivity;
			
			RotationDegrees = rot;
		}
		
	}
}
