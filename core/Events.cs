using Godot;
using System;

public partial class Events : Node
{
    [Signal] public delegate void PointsChangedEventHandler(int newPoints);

    [Signal] public delegate void LivesChangedEventHandler(int newLives);

}
