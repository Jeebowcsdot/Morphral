using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using Godot;

namespace Morph.Scripts;

public partial class StaminaWheel : Node2D
{
	public float StaminaMax;
	public float Stamina;
	public float StaminaPercent = 100.0f;
	public List<Texture2D> NormalTextureList { get; private set; } = new List<Texture2D>();
	public List<Texture2D> TiredTextureList { get; private set; } = new List<Texture2D>();
	
	private const string JsonPath = "res://Json/StaminaWheel.json";
	public Sprite2D Sprite; 
	private Player _player;
	
	public StaminaWheel(float playerStamina)
	{
		StaminaMax = playerStamina;
		LoadTextures();
	}
	
	public override void _Ready()
	{
		_player = this.GetParent<Player>();
		Stamina = _player.Stamina;
		StaminaMax = _player.StaminaMax;
		// Sprite = GetNode<Sprite2D>("Sprite2D");
		Sprite = new Sprite2D();
		Sprite.Texture = GD.Load<Texture2D>("res://Sprites/Stamina/Normal/wheelNormal16.png");
		Sprite.Scale = new Vector2(0.25f, 0.25f);
		AddChild(Sprite);

		Stamina = StaminaMax;
	}

	public void LowerStamina()
	{
		Stamina = _player.Stamina;
		if (Stamina <= 0)
		{
			_player.OnTired();
			_player.Defense = _player.BaseDefense * eFunction
				(16, (float)(Mathf.Log(0.5) / 16));
		}
		else
		{
			Sprite.Texture = NormalTextureList[GetTextureInt()];
			_player.Defense = _player.BaseDefense 
			* eFunction((16 - GetTextureInt()), 
				(float)(Mathf.Log(0.5)/16)); // Parameter k halves the stamina after the stamina ran out. 
		}
	}

	public float eFunction(float x, float k)
	{
		float function = Mathf.Pow(Mathf.E, x * k); // f(x) = e^(kx)
		return function;
	}

	public int GetTextureInt()
	{
		float ratio = Mathf.Clamp(Stamina / StaminaMax, 0f, 1f);
		int i = Mathf.Clamp((int)(ratio * 16.0f), 0, 16);
		return i;
	}

	public void StaminaReset()
	{
		Stamina = StaminaMax;
		Sprite.Texture = NormalTextureList[16];
	}
	
	// public void GetTired()
	// {
	// 	_sprite.Texture = TiredTextureList[0];
	// 	_player.CurrentStatus = Player.Status.Tired;
	// 	_player.Defense = _player.DefenseSubtraction;
	// }
	
	protected void LoadTextures()
	{
		if (!FileAccess.FileExists(JsonPath))
		{
			GD.PushError("Json not found.");
			return;
		}

		FileAccess file = FileAccess.Open(JsonPath, FileAccess.ModeFlags.Read);
		Variant data = Json.ParseString(file.GetAsText());
		Godot.Collections.Dictionary dataDict = data.AsGodotDictionary();
		dataDict.TryGetValue("normal", out Variant variantNormal);
		dataDict.TryGetValue("tired", out Variant variantTired);
		Godot.Collections.Array arrayNormal = variantNormal.AsGodotArray();
		Godot.Collections.Array arrayTired = variantTired.AsGodotArray();
		
		foreach (Variant item in arrayNormal)
		{
			Godot.Collections.Dictionary dict = item.AsGodotDictionary();
			string path = dict["path"].AsString();
			NormalTextureList.Add(
				GD.Load<Texture2D>(path));
		}
		
		foreach (Variant item in arrayTired)
		{
			Godot.Collections.Dictionary dict = item.AsGodotDictionary();
			string path = dict["path"].AsString();
			TiredTextureList.Add(
				GD.Load<Texture2D>(path));
		}
	}
}
