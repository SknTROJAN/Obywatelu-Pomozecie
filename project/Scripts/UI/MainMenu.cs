using Godot;
using System;

public partial class MainMenu : Control
{
    // Scena, która odpali się po kliknięciu Start
    [Export(PropertyHint.File, "*.tscn")]
    public string GameScenePath { get; set; } = "";

    public override void _Ready()
    {
        // Przyciski
        var startButton = GetNode<Button>("%StartButton");
        startButton.Pressed += OnStartPressed;
        GetNode<Button>("%SettingsButton").Pressed += OnSettingsPressed;
        GetNode<Button>("%CreditsButton").Pressed += OnCreditsPressed;
        GetNode<Button>("%ExitButton").Pressed += OnExitPressed;

        // Focus na Start, żeby od razu dało się chodzić po menu strzałkami / padem
        startButton.GrabFocus();
    }

    private void OnStartPressed()
    {
        // Zabezpieczenie przed pustą ścieżką - bez tego gra by się wywaliła przy zmianie sceny
        if (string.IsNullOrWhiteSpace(GameScenePath))
        {
            GD.Print("Start: brak ustawionej sceny gry - podepnijcie ją w inspektorze MainMenu (Game Scene Path)");
            return;
        }

        GetTree().ChangeSceneToFile(GameScenePath);
    }

    // Ekran ustawień
    private void OnSettingsPressed()
    {
        GD.Print("Settings: ekran ustawień jeszcze nie istnieje (zadanie #10)");
    }

    // Ekran z autorami
    private void OnCreditsPressed()
    {
        GD.Print("Credits: ekran autorów jeszcze nie istnieje");
    }

    // Wyjście z gry do pulpitu
    private void OnExitPressed()
    {
        GetTree().Quit();
    }
}
