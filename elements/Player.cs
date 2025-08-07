using Godot;
using System;


public partial class Player : CharacterBody2D
{
	private const float Speed = 300.0f;

	private static readonly PackedScene RocketScene =
	(PackedScene)ResourceLoader.Load("res://elements/rocker.tscn");

	public override void _PhysicsProcess(double delta)

	{
		if (Input.IsActionJustPressed("ui_accept"))
		{
			Shot();
		}

		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

		Vector2 velocity = direction * Speed;

		Velocity = velocity;

		MoveAndSlide();
	}

	private void Shot()
	{
		var rocket = (CharacterBody2D)RocketScene.Instantiate();
		rocket.GlobalPosition = GlobalPosition + new Vector2(0, -40);
		AddChild(rocket);
	}

	private void TakeDamage()
	{
		GetNode<Globals>("/root/Globals").LivesChanged(-1);

	}

}
