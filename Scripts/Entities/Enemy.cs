using System.Collections.Generic;
using System.Data.Common;
using Godot;

namespace Morph.Scripts;

public partial class Enemy : StaticBody2D
{
	// (Child-)Nodes
	protected Label DmgLabel;
	protected ProgressBar HealthBar;
	protected Label HpLabel;
	protected Area2D PlayerDetectionArea;
	protected CollisionShape2D PlayerDetectionCollision;
	private Timer _timer; 
	protected Player player { get; private set; }
	
	public List<Label> LabelArray = new List<Label>();
	public List<Timer> TimerArray = new List<Timer>();

	// In-Game Stats
	public float MaxHp { get; protected set; } = 100f;
	public float Hp { get; protected set; } = 100f;
	public float Defense { get; protected set; } = 10f;
	public float Attack { get; protected set; } = 10f;
	public float Speed { get; protected set; } = 10f;
	
	// Information
	protected bool isPlayerInRange = false;
	protected Vector2 lastRngVector = Vector2.Zero;

	// Others
	private Vector2 _labelPosition;
	private RandomNumberGenerator _rng;
	
	public override void _Ready()
	{
		// Setting Variables
		HpLabel = GetNode<Label>("HpLabel");
		DmgLabel = GetNode<Label>("DamageLabel");
		HealthBar = GetNode<ProgressBar>("HealthBar");
		_rng = new RandomNumberGenerator();
		PlayerDetectionArea = GetNode<Area2D>("PlayerZone");
		PlayerDetectionCollision = GetNode<CollisionShape2D>("PlayerZone/CollisionShape2D");
		_timer = GetNode<Timer>("WalkTimer");
		HandleDirTimeout();
		player = GetNode<Player>("/root/Main/TestPlayer");
		
		// Signals
		PlayerDetectionArea.BodyEntered += OnBodyChanged;
		PlayerDetectionArea.BodyEntered += OnBodyChanged;
		
		// Get Label Info
		_labelPosition = DmgLabel.Position;
		DmgLabel.CallDeferred("queue_free");
		
		// Health Bar setup
		HealthBar.MaxValue = MaxHp;
		HealthBar.Value = MaxHp;
		HpLabel.Text = Hp + " / " + MaxHp;

	}

	private void OnBodyChanged(Node2D body)
	{
		isPlayerInRange = !isPlayerInRange;
	}

	public override void _PhysicsProcess(double delta)
	{
		GD.Print(isPlayerInRange);
		if (isPlayerInRange)
		{
			GD.Print("agro");
			Position += TrackPlayerVector().Normalized() * Speed;
		}
		else
		{
			if (_timer == null)
			{
				_timer = new Timer();
				_timer.Timeout += HandleDirTimeout;
				_timer.WaitTime = _rng.RandfRange(4f, 8f);
				AddChild(_timer);
				_timer.Start();
			}
			Position += lastRngVector.Normalized() * Speed / 2f;
		}
	}

	private void HandleDirTimeout()
	{
		GD.Print("handling it");
		lastRngVector = RandomVector();
		_timer.CallDeferred("queue_free");
	}

	private Vector2 RandomVector()
	{
		Vector2 rngVector = new Vector2(
			_rng.RandfRange(-1f, 1f), _rng.RandfRange(-1f, 1f));
		return rngVector;
	}

	protected Vector2 TrackPlayerVector()
	{
		float dx = player.Position.X - this.Position.X;
		float dy = player.Position.Y - this.Position.Y;
		return new Vector2(dx, dy); 
	} 

	public void takeDamage(int dmg, Vector2 labelPos, bool isCrit = false)
	{
		Hp -= dmg;
		HealthBar.Value -= dmg;
		HpLabel.Text = Hp + " / " + MaxHp;
		Label label = new Label();
		label.AddThemeFontSizeOverride("font_size", 64);
		label.AddThemeFontOverride("font", GD.Load<Font>("res://Fonts/sigmarcyrillic.otf"));
		label.GlobalPosition = labelPos;
		label.Text = $"{dmg}";
		label.AddThemeConstantOverride("outline_size", 15);
		label.AddThemeColorOverride("font_outline_color", Colors.Black);
		if (isCrit)
		{
			label.AddThemeColorOverride("font_color", Colors.DarkOrange);
			label.AddThemeColorOverride("font_outline_color", new Color(225, 0, 0));
		}
		GetParent<Node2D>().AddChild(label);
		LabelArray.Add(label);
		CustomTimer timer = new CustomTimer(label);
		GetParent<Node2D>().AddChild(timer);
		timer.WaitTime = 1.0f;
		TimerArray.Add(timer);
		timer.Start();

		if (Hp <= 0)
		{
			MorphSkull skull = new MorphSkull();
			skull.GlobalPosition = this.GlobalPosition;
			GetParent<Node2D>().AddChild(skull);
			CallDeferred("queue_free");
		} 
	}

}
