using Godot;
using System;

public partial class Rocker : CharacterBody2D
{
	public const float Speed = 200;


	public override void _PhysicsProcess(double delta)
	{

		var collision = MoveAndCollide(Vector2.Up * Speed * (float)delta);

		if (collision != null)
		{
			var collider = collision.GetCollider();
			if (collider.HasMethod("Destroy"))
			{
				collider.Call("Destroy");
			}
			QueueFree();
		}

	}

	private void _on_visible_on_screen_notifier_2d_screen_exited()
	{
		GD.Print("Ракета вышла за экран");
		QueueFree();
	}
}
