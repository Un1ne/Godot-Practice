using Godot;
using System;

public partial class GodotSprite2D : Sprite2D
{
	private readonly int _speed = 100;
	private readonly float _angleSpeed = Mathf.Pi;
	public GodotSprite2D()
	{
		GD.Print("Hello world!");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
