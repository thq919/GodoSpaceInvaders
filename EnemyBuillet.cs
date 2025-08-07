using Godot;
using System;

public partial class EnemyBuillet : CharacterBody2D
{
	private float Speed = 30f;

	public override void _PhysicsProcess(double delta)
	{
		var collision = MoveAndCollide(Vector2.Down * (float)delta * Speed);
		if (collision != null)
		{
			var collider = collision.GetCollider();
			if (collider.HasMethod("TakeDamage"))
			{
				collider.Call("TakeDamage");
			}
			QueueFree();
		}

	}

	private void _on_visible_on_screen_enabler_2d_screen_exited()
	{
		GD.Print("пулька врага уничтожена");
		QueueFree();
	}
}
