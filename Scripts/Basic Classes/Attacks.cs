using Godot;
using System;
using Morph.Scripts;

public partial class Attacks : Control
{
	public Player.Characters Char;
	public string Name;
	public Texture2D Texture;
	public float Damage;
	public Player.Actions Action;

	private const int Numerator = 15;
	private const int Factor = 100;

	public Attacks(Player.Characters c, string n, Texture2D t, 
		float d, Player.Actions a)
	{
		Char = c;
		Name = n;
		Texture = t;
		Damage = d;
		Action = a;
	}

	// public Attacks(Player.Characters c, string n, Texture2D t)
	// {
	// 	Char = c;
	// 	Name = n;
	// 	Texture = t;
	// }

	public void DrawTexture()
	{
		TextureRect rect = new TextureRect();
		this.AddChild(rect);
		rect.Texture = Texture;
		Vector2 textureSize = Texture.GetSize();
		
		Label l = new Label();
		this.AddChild(l);
		l.Text = Name;
		l.Position = new Vector2(0.0f, textureSize.Y);
		l.Size = new Vector2(textureSize.X, textureSize.X / 5.0f);
		l.HorizontalAlignment = HorizontalAlignment.Center;
		l.VerticalAlignment = VerticalAlignment.Center;
		int i = Factor * Numerator / Name.Length;
		int s = Mathf.Clamp(i, 50, 165);
		l.AddThemeFontSizeOverride("font_size", s);
		l.AddThemeFontOverride("font", GD.Load<Font>("res://Fonts/sigmarcyrillic.otf"));

		// this.PivotOffset = new Vector2(textureSize.X / 2.0f, (textureSize.Y + textureSize.X / 5.0f) / 2.0f);
	}
}
