using Godot;
using Morph.Scripts;
using System;

public partial class MorphSkull : Item
{ // k = I[20; 50]

	// Item Values
	private const string Texture_Path = "res://Sprites/Items/Skull.png";
	private readonly Vector2 scale = new Vector2(0.2f, 0.2f);
	private float r = 50f;

	// Shader
	private readonly Shader _aura = GD.Load<Shader>("res://Shaders/Aura.gdshader");
	public MorphSkull()
	{
		texture = GD.Load<Texture2D>(Texture_Path);
		scaleFactor = scale;
		radius = r;
	}

	public override void _Ready()
	{
		isMorphItem = true;
		morphListAddition = Player.Characters.CayEnemy;

		// Base
		base._Ready();

		// Set Shader
		ColorRect crect = new ColorRect();
		crect.Material = new ShaderMaterial { Shader = _aura };
		crect.Size = new Vector2(750f, 750f);
		crect.Position = new Vector2(-375f, -375f);
		AddChild(crect);
	}
}
