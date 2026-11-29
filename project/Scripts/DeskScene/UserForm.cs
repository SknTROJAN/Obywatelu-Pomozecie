using Godot;
using System;

public partial class UserForm : Control
{
    private TextEdit _userPromptTextEdit;
    private Button _submitButton;

    public override void _Ready()
    {
        _userPromptTextEdit = GetNode<TextEdit>("UserPromptTextEdit");
        _submitButton = GetNode<Button>("SubmitButton");

        _submitButton.Pressed += OnButtonSubmitPressed;
    }

    private void OnButtonSubmitPressed()
    {
        GD.Print("User Prompt: " + _userPromptTextEdit.Text);   
        _userPromptTextEdit.Text = "";
    }
}
