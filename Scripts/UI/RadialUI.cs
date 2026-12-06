using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks.Dataflow;
using Godot;

namespace Morph.Scripts.UI;

// [Tool]
public partial class RadialUI : Control
{
	[Export] public Color BgColor { get; set; } = new Color(0.0f, 0.0f, 0.0f, 100.0f/255.0f);
	[Export] public Color LineColor { get; set; } = new Color(255.0f, 255.0f, 255.0f, 100.0f/255.0f);
	[Export] public Color SelectionColor { get; set; } = new Color(255f, 255f, 255f, 100f);

	[Export] public int Radius { get; set; } = 1024;
	[Export] public int Width { get; set; } = 8;

	[Export] public int InnerRadius { get; set; } = 128;
	[Export] public int InnerWidth { get; set; } = 8;
	
	public List<Attacks> Options { get; private set; } = new List<Attacks>();
	private Player _player;
	// private int _selection = -1;

	public RadialUI(Godot.Collections.Dictionary
		<Player.Characters, Godot.Collections.Array<Attacks>> dict, Player pl)
	{
		_player = pl;
		Godot.Collections.Array<Attacks> a = dict.Values.First();
		AttackUpdate(a);
	}
	
	private void AttackUpdate(Godot.Collections.Array<Attacks> attacks)
	{
		Options.Clear();
		foreach (Attacks a in attacks)
		{
			Options.Add(a);
		}
	}

	private float w;
	private float h;
	public override void _Ready()
	{
		w = GetViewport().GetVisibleRect().Size.X;
		h = GetViewport().GetVisibleRect().Size.Y;
		this.Position = new Vector2(w / 2f, h / 2f);
	}
	
	public override void _Draw()
	{
		DrawCircle(Vector2.Zero, Radius, BgColor);
		DrawArc(Vector2.Zero, Radius, 0.0f, 2 * Mathf.Pi, 128, LineColor, Width, true);
		DrawCircle(Vector2.Zero, InnerRadius, BgColor);
		DrawArc(Vector2.Zero, InnerRadius, 0.0f, 2 * Mathf.Pi, 128, LineColor, InnerWidth, true);

		if (Options.Count >= 3)
		{
			for (int i = 0; i <= Options.Count - 1; i++)
			{
				float rads = 2 * Mathf.Pi * i / (Options.Count - 1);
				Vector2 P = Vector2.FromAngle(rads);
				DrawLine(P*InnerRadius, P*Radius, LineColor, InnerWidth, true);
			}
		}
		else if (Options.Count == 2)
		{
			Vector2 P1positive = new Vector2(InnerRadius, 0);
			Vector2 P2positive = new Vector2(Radius, 0);
			Vector2 P1negative = new Vector2(-InnerRadius, 0);
			Vector2 P2negative = new Vector2(-Radius, 0);
			
			DrawLine(P1positive, P2positive, LineColor, InnerWidth, true);
			DrawLine(P1negative, P2negative, LineColor, InnerWidth, true);
			if (GetParent<CanvasLayer>().GetChildCount() == 1)
			{
				Vector2 dr = new Vector2(0.0f, Radius) - new Vector2(0.0f, InnerRadius);
				int i = 0;
				foreach (Attacks a in Options)
				{
					GetParent<CanvasLayer>().AddChild(a);
					a.DrawTexture();
					a.Scale = new Vector2(0.5f, 0.5f);
					if (i == 0)
					{
						a.Position = (new Vector2(w / 2f, h / 2f) - dr / 2f) + new Vector2(-312.5f, -482.5f);
						i++;
					}
					else
					{
						a.Position = (new Vector2(w / 2f, h / 2f) - dr / 2f) + new Vector2(-312.5f, -482.5f) + new Vector2(0f, Radius);
						i = 0;
					}
				}
			}

			// switch (_selection)
			// {
			// 	case 0:
			// 		
			// }
		}
		Vector2 mousePos =  GetViewport().GetMousePosition();
		DrawLine(mousePos - new Vector2(w / 2f, h / 2f), Vector2.Zero, Colors.White, Width, true);
	}

	public int GetSelectionInt()
	{
		if (!GetParent<CanvasLayer>().Visible)
		{
			// _selection = -1;
			return -1;
		}
		int s = 0;
		Vector2 mousePos = GetViewport().GetMousePosition() - new Vector2(w/2f, h/2f);
		if (mousePos.Length() < InnerRadius)
		{
			// _selection = -1;
			s = -1;
		}
		else if (mousePos.Length() < Radius && mousePos.Length() >= InnerRadius)
		{
			if (mousePos.Y < 0)
			{
				// _selection = 0;
				s = 0;
				
			}
			else
			{
				// _selection = 1;
				s = 1;
			}
		}
		return s;
	}
	
	public override void _Process(double delta)
	{
		QueueRedraw();
	}

public override void _Input(InputEvent @event)
	{
		if (GetParent<CanvasLayer>().Visible == true)
		{
			Engine.TimeScale = 0.1f;
		}
		else
		{
			Engine.TimeScale = 1f;
		}
	}
}
