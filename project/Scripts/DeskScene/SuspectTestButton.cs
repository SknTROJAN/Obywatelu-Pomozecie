using Godot;
using System;

// Przycisk testowy do inicjalizacji Suspect
public partial class SuspectTestButton : Button
{
    // Wartości startowe 
    [Export] public float StartPatience { get; set; } = 100f;
    [Export] public float StartStress { get; set; } = 30f;
    [Export] public float StartTrust { get; set; } = 50f;

    private Suspect _suspect;

    public override void _Ready()
    {
        Pressed += OnPressed;
    }

    private void OnPressed()
    {
        if (_suspect != null)
        {
            GD.Print("SuspectTestButton: Suspect już istnieje, nie tworzę kolejnego");
            return;
        }

        _suspect = new Suspect { Name = "Suspect" };
        GetParent().AddChild(_suspect);

        // Placeholder dla JSON
        _suspect.Init("{}", StartPatience, StartStress, StartTrust);

        GD.Print($"Suspect: cierpliwość {_suspect.Patience}, stres {_suspect.Stress}, zaufanie {_suspect.Trust}, " +
                 $"JSON {_suspect.ContextJson.Length} znaków, stan końcowy {_suspect.FinalState}");
    }
}
