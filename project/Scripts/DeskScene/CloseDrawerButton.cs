using Godot;
using System;

public partial class CloseDrawerButton : Button
{
	private Node _root;

	public override void _Ready()
	{
		this.Pressed += OnButtonSubmitPressed;
	}

	private void OnButtonSubmitPressed()
	{
		GetParent().QueueFree();
	}
}
