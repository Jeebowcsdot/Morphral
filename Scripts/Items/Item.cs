using Godot;
using Morph.Scripts;
using System;

public partial class Item : Node2D
{
	protected Texture2D texture = new(); 
	protected Vector2 scaleFactor = Vector2.One;
	protected float radius = 10f;
	protected bool isMorphItem = false;
	protected Player.Characters morphListAddition;
	private Player _player;
	public override void _Ready()
	{
		_player = GetNode<Player>("/root/Main/TestPlayer");

		Sprite2D sprite = new Sprite2D();
		sprite.Texture = texture;
		sprite.Scale = scaleFactor;
		AddChild(sprite);

		Area2D pickupArea = new Area2D();
		pickupArea.BodyEntered += OnPickupAreaEntered;
		AddChild(pickupArea);

		CollisionShape2D range = new CollisionShape2D();
		range.Shape = new CircleShape2D();
		((CircleShape2D)(range.Shape)).Radius = radius;
		pickupArea.AddChild(range);
	}

	protected void OnPickupAreaEntered(Node2D body)
	{
		if (body.IsInGroup("Player")) {
			if (isMorphItem)
			{
				_player.MorphList.Add(morphListAddition);
			}
			_player.mayMorph = true;
			this.CallDeferred("queue_free");
		}
	}
}
