using Godot;
using System;

public partial class TitleScreen : Control
{
	private Button _startButton;

	public override void _Ready()
	{
		_startButton = GetNode<Button>("Button");
		GD.Print(_startButton);
		_startButton.Pressed += OnButtonPressed;
		GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		GD.Print("runs");
	}

	private void OnButtonPressed()
	{
		GD.Print("pressed");
		GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		GD.Print("input");
		GetTree().ChangeSceneToFile("res://Scenes/Main.tscn");
	}
}
