using Godot;
using System;

public partial class Enemy : CharacterBody2D

{
	private RayCast2D rayL;
	private RayCast2D rayR;
	private RayCast2D rayT;
	private RayCast2D rayB;
	private static readonly PackedScene RocketScene =
(PackedScene)ResourceLoader.Load("res://elements/enemy_buillet.tscn");

	public void Destroy()
	{
		GetNode<Globals>("/root/Globals").PointsChanged(1);
		QueueFree();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (
			rayL.IsColliding() ||
			rayR.IsColliding() ||
			rayT.IsColliding() ||
			rayB.IsColliding()
		)
		{
			var tree = GetTree();
			tree.CallGroup("enemy_group", "ChDirection");
		}
	}


	public override void _Ready()
	{
		rayL = GetNode<RayCast2D>("RayCastLeft");
		rayR = GetNode<RayCast2D>("RayCastRight");
		rayT = GetNode<RayCast2D>("RayCastTop");
		rayB = GetNode<RayCast2D>("RayCastBottom");
		rayL.Enabled = true;
		rayR.Enabled = true;
		rayT.Enabled = true;
		rayB.Enabled = true;
	}


	public void Shot()
	{

		GD.Print("SHOT");
		var rocket = (CharacterBody2D)RocketScene.Instantiate();
		rocket.GlobalPosition = GlobalPosition + new Vector2(0, 40);
		AddChild(rocket);
	}



}
