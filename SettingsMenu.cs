using Godot;
using System;

public partial class SettingsMenu : Control
{
	private HSlider _volumeSlider;
	private CheckBox _fullscreenCheck;
	private Button _backButton;

	public override void _Ready()
	{
		_volumeSlider = GetNode<HSlider>("VBoxContainer/VolumeSlider");
		_fullscreenCheck = GetNode<CheckBox>("VBoxContainer/FullscreenCheck");
		_backButton = GetNode<Button>("VBoxContainer/BackButton");

		int busIdx = AudioServer.GetBusIndex("Master");
		_volumeSlider.Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(busIdx));
		_fullscreenCheck.ButtonPressed = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen;

		// Conecta os sinais via código (opcional, caso não conecte pelo editor)
		_volumeSlider.ValueChanged += OnVolumeSliderValueChanged;
		_fullscreenCheck.Toggled += OnFullscreenCheckToggled;
		_backButton.Pressed += OnBackButtonPressed;
	}

	private void OnVolumeSliderValueChanged(double value)
	{
		int busIdx = AudioServer.GetBusIndex("Master");
		float safeValue = Mathf.Max((float)value, 0.0001f);
		AudioServer.SetBusVolumeDb(busIdx, Mathf.LinearToDb(safeValue));
	}

	private void OnFullscreenCheckToggled(bool toggledOn)
	{
		if (toggledOn)
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
		}
		else
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
		}
	}

	private void OnBackButtonPressed()
	{
		Hide();
	}
}
