using Godot;
using System;

// Menu główne gry - scena: Scenes/UI/main_menu.tscn
// Tutaj jest TYLKO logika przycisków. Cały wygląd (tło, przyciski, czcionki, kolory, tytuł) siedzi w scenie
// i w Assets/main_menu_theme.tres, więc graficy mogą go podmieniać w edytorze bez grzebania w kodzie
// Instrukcja podmiany grafik: docs/main_menu.md
public partial class MainMenu : Control
{
    // Scena, która odpali się po kliknięciu Start - ustawiacie ją w inspektorze węzła MainMenu (pole "Game Scene Path")
    // Na razie pusta, bo na mainie nie ma jeszcze sceny gry (biurko jest na branchu desk-prototype)
    [Export(PropertyHint.File, "*.tscn")]
    public string GameScenePath { get; set; } = "";

    public override void _Ready()
    {
        // Przyciski szukamy po unikalnych nazwach (%), więc można je dowolnie przesuwać w drzewie sceny
        // ALE nie zmieniajcie nazw węzłów (StartButton, SettingsButton, CreditsButton, ExitButton), bo kod ich nie znajdzie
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

    // TODO (#10): podpiąć ekran ustawień, jak będzie gotowy
    private void OnSettingsPressed()
    {
        GD.Print("Settings: ekran ustawień jeszcze nie istnieje (zadanie #10)");
    }

    // TODO: podpiąć ekran z autorami, jak powstanie
    private void OnCreditsPressed()
    {
        GD.Print("Credits: ekran autorów jeszcze nie istnieje");
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }
}
