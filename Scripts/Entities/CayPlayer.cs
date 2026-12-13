using Godot;
using Morph.Scripts;
using System;

public partial class CayPlayer : Player
{
	private AnimatedSprite2D _sprite;
	public override void _Ready()
	{	
		// Set up variables
		_sprite = GetNode<AnimatedSprite2D>("PlayerSpriteAnimated");

		// Stats
		Speed = 800f;
		SprintSpeed = 1200f;
		Acceleration = 100f;

		BaseAttack = 35f;
		KickDamage = 25f;
		Defense = 12f;
		BaseDefense = 12f;
		DefenseSubtraction = 10f;
		Stamina = 80f;

		// Basic Setup
		if (!MorphList.Contains(Characters.CayEnemy))
		{
			MorphList.Add(Characters.CayEnemy);
		}
		PlayerChar = Characters.CayEnemy;
		_sprite.Play("Idle");

		// Base
		base._Ready();

	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
	
		if (Input.IsActionJustPressed("Dash") && CurrentStatus != Status.Tired && Direction != Vector2.Zero && !CooldownActions.Contains(Actions.Dash))
			{
				ChangeStamina(-15.0f);
				Timer timer = new Timer();
				timer.WaitTime = 0.1f;
				timer.Timeout += () => OnDashTimeout(timer);
				GetParent<Node2D>().AddChild(timer);
				timer.Start();
				SpawnCooldownBar(nBar, this, 1.0f, Actions.Dash, "Dash");
				Velocity = Direction * Speed * 5.0f;
			}
	}

	private void OnDashTimeout(Timer timer)
	{
		timer.CallDeferred("queue_free");
		Velocity = Vector2.Zero;
	}

}
