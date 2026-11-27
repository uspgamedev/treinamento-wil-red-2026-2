using Godot;
using System;

public partial class ResolutionMenu : Control
{
	private OptionButton _resolutionButton;

	private readonly Vector2I[] _resolutions =
	{
		new Vector2I(640, 360),
		new Vector2I(640, 480),
		new Vector2I(1024, 768),
		new Vector2I(1280, 720),
		new Vector2I(1920, 1080),
		new Vector2I(2560, 1440)
	};
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_resolutionButton = GetNode<OptionButton>("OptionButton");
		_resolutionButton.Clear();

		foreach (Vector2I res in _resolutions)
		{
			_resolutionButton.AddItem($"{res.X}x{res.Y}");
		}

		_resolutionButton.Selected = 0;
		_resolutionButton.ItemSelected += OnResolutionSelected;
	}

	private void OnResolutionSelected(long index)
	{
		Vector2I targetSize = _resolutions[(int)index];
		DisplayServer.WindowSetSize(targetSize);
		CenterWindow(targetSize);
	}

	private void CenterWindow(Vector2I windowSize)
	{
		Vector2I screenSize = DisplayServer.ScreenGetSize();
		Vector2I centeredPos = (screenSize - windowSize) / 2;
		DisplayServer.WindowSetPosition(centeredPos);
	}
}
