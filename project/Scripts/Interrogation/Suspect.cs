using Godot;
using System;

// Statystyki przesłuchiwanego
public enum SuspectStat
{
    Patience,
    Stress,
    Trust
}

// Stany końcowe przesłuchania
public enum SuspectFinalState
{
    None,       // przesłuchanie trwa
    Breakdown,  // załamanie
    Panic,      // panika
    Shutdown,   // zamknięcie się
    Fainting    // zasłabnięcie
}

public partial class Suspect : Node
{
    private const float MinStat = 0f;
    private const float MaxStat = 100f;

    [Signal]
    public delegate void PatienceChangedEventHandler(float value);

    [Signal]
    public delegate void StressChangedEventHandler(float value);

    [Signal]
    public delegate void TrustChangedEventHandler(float value);

    [Signal]
    public delegate void FinalStateChangedEventHandler(SuspectFinalState state);

    public float Patience { get; private set; }
    public float Stress { get; private set; }
    public float Trust { get; private set; }

    // Surowy JSON kontekstu
    public string ContextJson { get; private set; } = "";

    public SuspectFinalState FinalState { get; private set; } = SuspectFinalState.None;

    public void Init(string contextJson, float patience, float stress, float trust)
    {
        ContextJson = contextJson ?? "";
        SetStat(SuspectStat.Patience, patience);
        SetStat(SuspectStat.Stress, stress);
        SetStat(SuspectStat.Trust, trust);
        SetFinalState(SuspectFinalState.None);
    }

    public void IncreaseStat(SuspectStat stat, float points)
    {
        if (!IsValidPoints(points))
        {
            return;
        }

        SetStat(stat, GetStat(stat) + points);
    }

    public void DecreaseStat(SuspectStat stat, float points)
    {
        if (!IsValidPoints(points))
        {
            return;
        }

        SetStat(stat, GetStat(stat) - points);
    }

    public void SetFinalState(SuspectFinalState state)
    {
        FinalState = state;
        EmitSignal(SignalName.FinalStateChanged, (int)state);
    }

    private float GetStat(SuspectStat stat)
    {
        return stat switch
        {
            SuspectStat.Patience => Patience,
            SuspectStat.Stress => Stress,
            SuspectStat.Trust => Trust,
            _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, "Nieznana statystyka przesłuchiwanego")
        };
    }

    private static bool IsValidPoints(float points)
    {
        if (points < 0f)
        {
            GD.PushWarning($"Suspect: ujemna liczba punktów ({points}) - użyj drugiej metody (Increase/Decrease)");
            return false;
        }

        return true;
    }

    private void SetStat(SuspectStat stat, float value)
    {
        var clamped = Mathf.Clamp(value, MinStat, MaxStat);

        switch (stat)
        {
            case SuspectStat.Patience:
                Patience = clamped;
                EmitSignal(SignalName.PatienceChanged, clamped);
                break;
            case SuspectStat.Stress:
                Stress = clamped;
                EmitSignal(SignalName.StressChanged, clamped);
                break;
            case SuspectStat.Trust:
                Trust = clamped;
                EmitSignal(SignalName.TrustChanged, clamped);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(stat), stat, "Nieznana statystyka przesłuchiwanego");
        }
    }
}
