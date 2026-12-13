using Godot;
using System;

public partial class MorphSkull : Item
{ // k = I[20; 50]

	// Item Values
	private const string Texture_Path = "res://Sprites/Items/Skull.png";
	private readonly Vector2 scale = new Vector2(0.2f, 0.2f);
	private float r = 315f;

	// Shader
	private readonly Shader _aura = GD.Load<Shader>("res://Shaders/Aura.gdshaders");
	public MorphSkull()
	{
		texture = GD.Load<Texture2D>(Texture_Path);
		scaleFactor = scale;
		radius = r;
	}

	public override void _Ready()
	{
		// Base
		base._Ready();

		// Set Shader
		ShaderMaterial shader = new ShaderMaterial();
		shader.Shader = _aura;

		ColorRect crect = new ColorRect();
		crect.Material = shader;
		crect.Size = new Vector2(500f, 500f);
	}

    // public override void _PhysicsProcess(double delta)
    // {
	// 	// Base
    //     base._PhysicsProcess(delta);

	// 	// Set parameter k
    // }
}
