using Godot;
using System;

public partial class OpenDrawer : Button
{
	[Export]
	private PackedScene _drawerScene;

	[Export]
	private Node _drawerHost;

	private Node _overlay;

	public override void _Ready()
	{
		this.Pressed += OnButtonSubmitPressed;
	}

	private void OnButtonSubmitPressed()
	{
		Node childRoot = _drawerScene.Instantiate();

		_drawerHost.AddChild(childRoot);
	}
}
