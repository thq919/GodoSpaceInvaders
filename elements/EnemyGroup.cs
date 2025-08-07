using Godot;
using System;

public partial class EnemyGroup : Node2D
{
	private Vector2 direction = Vector2.Right;
	private float speed = 100.0f;
	private float speedBoost = 50f;
	private float RowStep = 30.0f;
	private Timer blockTimer;
	private Timer shotTimer;

	public override void _Ready()
	{
		blockTimer = GetNode<Timer>("BlockTimer");
		shotTimer = GetNode<Timer>("ShotTimer");
	}

	public override void _Process(double delta)
	{
		GlobalPosition += direction * speed * (float)delta;
	}


	private void ChDirection()

	{
		if (blockTimer.TimeLeft > 0)
		{
			return;
		}
		if (direction == Vector2.Right)
		{
			direction = Vector2.Left;
		}
		else
		{
			direction = Vector2.Right;
		}
		speed += speedBoost;
		GlobalPosition = new Vector2(GlobalPosition.X, GlobalPosition.Y + RowStep);
		blockTimer.Start();
	}

	private void Shot()
	{

	}

	private void _on_shot_timer_timeout()
	{
		var enemys = GetTree().GetNodesInGroup("enemy");
		if (enemys.Count > 0)
		{
			var enemy = enemys.PickRandom();
			if (enemy.HasMethod("Shot"))
			{
				enemy.Call("Shot");
			}
		}
	}



}
