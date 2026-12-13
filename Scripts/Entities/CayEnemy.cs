using Godot;
using Morph.Scripts;
using System;

public partial class CayEnemy : Enemy
{
	private AnimatedSprite2D _sprite;
	private Vector2 _initialScale;
	public override void _Ready()
	{
		// Base
		base._Ready();

		// Statistics
		MaxHp = 250f;
		Defense = 20f;
		Attack = 18f;
		Speed = 8f;

		// Setting variables
		_sprite = GetNode<AnimatedSprite2D>("EnemySprite");
		_initialScale = Scale;

		// Basic OnReady Setup
		_sprite.Play("Idle");
	}

	public override void _PhysicsProcess(double delta)
	{
		// Base
		base._PhysicsProcess(delta);
		
		// Specific Enemy AI
		Vector2 dir = Vector2.Zero;

		if (isPlayerInRange) { dir = TrackPlayerVector().Normalized(); }
		else { dir = lastRngVector; }

		if (dir.X > 0)
		{
			Scale = new Vector2(_initialScale.X, -Mathf.Abs(_initialScale.Y));
			Rotation = Mathf.Pi;
		}
		else if (dir.X < 0)
		{
			Scale = _initialScale;
			Rotation = 0f;
		}
	}
	
}
