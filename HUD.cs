using Godot;

public partial class HUD : CanvasLayer
{
	[Signal]
	public delegate void StartGameEventHandler();

	private VBoxContainer _menu;
	private VBoxContainer _overlay;
	private VBoxContainer _death;
	private Label _score;
	private Label _highScore;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_menu = GetNode<VBoxContainer>("Menu");
		_overlay = GetNode<VBoxContainer>("GameOverlay");
		_death = GetNode<VBoxContainer>("GameOverlay/DeathMsg");
		_score = GetNode<Label>("GameOverlay/ScoreLabel");
		_highScore = GetNode<Label>("GameOverlay/HBoxContainer/HighScore");
		
		GetNode<Control>("SettingsMenu").Hide();
		_overlay.Hide();
		_menu.Show();
	}
	
	public void ShowMessage(string text)
	{
		var messageLabel = GetNode<Label>("GameOverlay/DeathMsg/MessageLabel");
		messageLabel.Text = text;
		messageLabel.Show();
	}

	public async void ShowGameOver()
	{
		_death.Show();
		_score.Hide();
		ShowMessage("\nGame Over\nHighscore : " + _highScore.Text + "\n");
	}

	public void UpdateScore(int score)
	{
		_score.Text = score.ToString();
		if (_highScore.Text.ToInt()<score) {
			_highScore.Text = score.ToString();
		}
	}

	public void OnStartButtonPressed()
	{
		_menu.Hide();
		_overlay.Show();
		_score.Show();
		if (_highScore.Text=="0"){
			GetNode<HBoxContainer>("GameOverlay/HBoxContainer").Hide();
		} else {
			GetNode<HBoxContainer>("GameOverlay/HBoxContainer").Show();
		}
		_death.Hide();
		EmitSignal(SignalName.StartGame);
	}
	
	public void OnMenuButtonPressed()
	{
		_overlay.Hide();
		_menu.Show();
	}
	
	public void OnConfigButtonPressed(){
		GetNode<Control>("SettingsMenu").Show();
		_menu.Hide();
	}
	
	public void OnSettingsMenuVisibilityChanged(){
		_menu.Show();
	}

	public void OnExitButtonPressed(){
		GetTree().Quit();
	}
}
