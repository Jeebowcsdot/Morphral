using Godot;
using Morph.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class PauseMenu : Control
{
	// Child Nodes
	private ColorRect _colorRect;
	private ColorRect _blurRect;
	private Label _pauseText;
	private Label _coolText;
	private VBoxContainer _vBoxContainer;
	private Godot.Collections.Array<Node> _vBoxLabels;

	// Nodes
	private Player _player;
	private CanvasLayer _parent;
	
	// Const
	private float _w;
	private float _h;

	// Information
	private List<Vector2> _labelPositions = new();
	private List<Vector2> _labelSizes = new();

	// Shaders, Texture
	private ShaderMaterial _blurShader;
	private ShaderMaterial _colorShader;
	private readonly Color _selectedFontColor = new Color(255f, 178f, 88f);
	private readonly Color _selectedOutlineColor = new Color(196f, 32f, 0f);
	private readonly Color _selectedPressedColor = new Color(170f, 88f, 0f);
	private readonly Font _sigmaFont = GD.Load<Font>("res://Fonts/sigmarcyrillic.otf");
	private Button _restartButton;
	
	public override void _Ready()
	{
		// set vars
		_w = GetViewport().GetVisibleRect().Size.X;
		_h = GetViewport().GetVisibleRect().Size.Y;
		_colorRect = GetNode<ColorRect>("BgShaderRect");
		_blurRect = GetNode<ColorRect>("BgBlurRect");
		_pauseText = GetNode<Label>("PauseText");
		_coolText = GetNode<Label>("CoolText");
		_vBoxContainer = GetNode<VBoxContainer>("VBoxContainer");
		_vBoxLabels = _vBoxContainer.GetChildren();
		_player = GetNode<Player>("/root/Main/TestPlayer");
		_parent = GetParent<CanvasLayer>();
		_restartButton = GetNode<Button>("RestartButton");

		_colorShader = _colorRect.Material as ShaderMaterial;
		_blurShader = _blurRect.Material as ShaderMaterial;


		// signals
		_parent.VisibilityChanged += OnVisibilityChanged;
		_restartButton.Pressed += OnRestartButtonPressed;

		// On ready Setup
		_colorRect.Size = new Vector2(_w, _h);
		_blurRect.Size = new Vector2(_w, _h);
		_parent.Hide();

		// Label setup
		_pauseText.Position = new Vector2(
			_w / 50f, _h / 8f - _pauseText.Size.Y / 2f);
		_pauseText.Text = "Pause";
		_pauseText.AddThemeFontSizeOverride("font_size", 200 * (int)(_h / 2160f));
		_pauseText.AddThemeFontOverride("font", _sigmaFont);
		_pauseText.AddThemeColorOverride("font_outline", Colors.Black);
		_pauseText.AddThemeConstantOverride("font_outline_size", 15 * (int)(_h / 2160f));
		_pauseText.AddThemeColorOverride("font_color", Colors.White);
		// _pauseText.MouseEntered += () => OnLabelAreaEntered(_pauseText);
		// Connect("meta_clicked", _pauseText, "")

		_coolText.Position = new Vector2(
			_w - _coolText.Size.X, _h - _coolText.Size.Y);
		_coolText.HorizontalAlignment = HorizontalAlignment.Right;
		_coolText.Text = "Morphral \n Terra Week 7 \n v0.0.7 \n ^~^";
		_coolText.AddThemeFontOverride("font", _sigmaFont);
		_coolText.AddThemeColorOverride("outline_color", Colors.Black);
		_coolText.AddThemeFontSizeOverride("font_size", 25 * (int)(_h / 2160f));
		_coolText.AddThemeConstantOverride("font_outline_size", 5 * (int)(_h / 2160f));
		_coolText.AddThemeColorOverride("font_color", Colors.White);

		_vBoxContainer.Position = new Vector2(
		_w / 25f, 2 * _h / 8f);

		foreach (Node n in _vBoxLabels)
		{
			Label l = n as Label;
			if (l == null) { GD.PushError("Label is null"); return; }

			l.AddThemeFontOverride("font", _sigmaFont);
			l.AddThemeFontSizeOverride("font_size", 80 * (int)(_h / 2160f));
			l.AddThemeConstantOverride("outline_size", 5 * (int)(_h / 2160f));
			l.AddThemeColorOverride("font_outline_color", Colors.Black);
			l.AddThemeColorOverride("font_color", Colors.White);
			Vector2 labelPos = _vBoxContainer.Position + l.Position;

			_labelPositions.Add(labelPos);
			_labelSizes.Add(l.Size);
		}
	}

	private void OnRestartButtonPressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/TitleScreen.tscn");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		Vector2 mousePos = GetViewport().GetMousePosition();
	}

	public override void _Input(InputEvent @event)
	{
		if (Input.IsActionJustPressed("Pause"))
		{
			_parent.Visible = !_parent.Visible;
			_player.inPauseMenu = _parent.Visible;
			if (GetTree().Paused || Engine.TimeScale != 1f) 
			{
				 Engine.TimeScale = 1f;
				 GetTree().Paused = false; 
			}
		}
	}

	private Tween shaderTween;
	private Tween timeTween;

	private void OnVisibilityChanged()
	{
		shaderTween?.Kill();
		timeTween?.Kill();
		if (!_parent.Visible)
		{
			SetParameter(0f);
			Engine.TimeScale = 1f;
			GetTree().Paused = false;
			return;
		}
		SetParameter(0f);

		shaderTween = GetTree().CreateTween();
		shaderTween.Finished += () => ShaderTweenFinished(shaderTween);
		shaderTween.TweenMethod(Callable.From<float>(SetParameter), 0f, 0.55f, 0.5f);

		timeTween = GetTree().CreateTween();
		timeTween.Finished += () => TweenFinished(timeTween);
		timeTween.TweenMethod(Callable.From<float>(SetEngineTime), 1f, 0.1f, 0.2f);
	}

	private void SetParameter(float parameter)
	{
		_colorShader?.SetShaderParameter("t", parameter);
	}

	private void SetEngineTime(float scale)
	{
		Engine.TimeScale = scale;
	}

	private void ShaderTweenFinished(Tween tween)
	{
		tween.Kill();
	}

	private void TweenFinished(Tween tween)
	{
		if (!_parent.Visible) { Engine.TimeScale = 1f;return; }
		GetTree().Paused = true;
		tween.Kill();
		
	}
}
