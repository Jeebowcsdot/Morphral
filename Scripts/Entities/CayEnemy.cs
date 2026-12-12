using Godot;
using Morph.Scripts;
using System;

public partial class CayEnemy : Enemy
{
	private AnimatedSprite2D _sprite;
		public override void _Ready()
	{
		// Statistics
		MaxHp = 250f;
		Defense = 20f;
		Attack = 18f;
		Speed = 8f;

		// Base
		base._Ready();

		// Setting variables
		_sprite = GetNode<AnimatedSprite2D>("EnemySprite");

		// Basic OnReady Setup
		_sprite.Play("Idle");
	}
}
