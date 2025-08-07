using Godot;
using System;

public partial class Hud : MarginContainer
{

	private Label _label;
	private Events _events;
	int _points = 0;

	public override void _Ready()
	{
		// Получаем ноды с проверкой
		_events = GetNodeOrNull<Events>("/root/Events");
		_label = GetNodeOrNull<Label>("VBoxContainer/HBoxContainer/Label");

		if (_events == null || _label == null)
		{
			GD.PrintErr("Не найдены необходимые ноды!");
			return;
		}


		// Правильный способ подписки
		_events.PointsChanged += HandlePointsChanged;
	}

	private void HandlePointsChanged(int newPoints)
	{
		_points = newPoints;
		_label.Text = _points.ToString();
		GD.Print($"Points updated: {_points}");
	}


}
