using Godot;
using System;

public partial class LivesBar : HBoxContainer
{
	private Events _events;
	private Globals _globals;

	[Export] private LivePoint _livesPoint;
	private static readonly PackedScene _livesScene =
(PackedScene)ResourceLoader.Load("res://elements/live_point.tscn");

	int _lives = 0;

	public override void _Ready()
	{
		_events = GetNodeOrNull<Events>("/root/Events");
		_globals = GetNodeOrNull<Globals>("/root/Globals");

		_livesPoint = GetNode<LivePoint>("/VBoxContainer/HBoxContainer/LivesBar/LivePoint");

		_events.LivesChanged += LivesChanged;
		LivesChanged(_globals.lives);
		GD.Print("_globals.lives:" + _globals.lives);
		GD.Print("_events:" + _events);
		GD.Print("_globals:" + _globals);
		GD.Print("_livesPoint:" + _livesPoint);

	}

	public override void _Process(double delta)
	{
	}

	public void LivesChanged(int lives)
	{
		GD.Print("LivesChanged called:" + _livesPoint);

		var diff = lives - GetChildCount();

		if (diff > 0)
		{
			for (int i = 0; i < diff; i++)
			{
				AddLive();
			}
		}
		else if (diff < 0)
		{
			for (int i = 0; i < -diff; i++)
			{
				RemoveLive();
			}
		}
	}

	public void AddLive()
	{
		GD.Print("_livesPoint:" + _livesPoint);

		AddChild(_livesScene.Instantiate());
	}

	public void RemoveLive()
	{
		GetChild(0).QueueFree();
	}
}
