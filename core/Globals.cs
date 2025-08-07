using Godot;
using System;

public partial class Globals : Node
{
    private Events events;
    public override void _Ready()
    {
        events = GetNode<Events>("/root/Events");
    }


    public int points = 0;
    public int lives = 3;


    public void PointsChanged(int diff)
    {
        points += diff;
        GD.Print("PointsChanged invoked");
        events.EmitSignal(nameof(Events.PointsChanged), points);

    }

    public void LivesChanged(int diff)
    {
        lives += diff;
        GD.Print("LivesChanged invoked");
        events.EmitSignal(nameof(Events.LivesChanged), lives);
    }
}
