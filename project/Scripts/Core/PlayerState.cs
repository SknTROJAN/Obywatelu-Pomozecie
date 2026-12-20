using Godot;
using System;
using System.Collections.Generic;

public enum sanityLevel { Stable, Strained, Paranoid, Delusional, Broken };

public partial class PlayerState : Node
{
    [Signal] public delegate void SanityChangedEventHandler(float newSanity);

    [Signal] public delegate void SanityReachedZeroEventHandler();

    [Signal] public delegate void CurrencyChangedEventHandler();

    [Signal] public delegate void DrawerUpdatedEventHandler();
    private float _sanity = 100f;

    public float Sanity
    {
        get => _sanity; 
        set
        {
            float oldSanity = _sanity;
            _sanity = Mathf.Clamp(value, 0.0f, 100.0f);

            if (_sanity != oldSanity)
            {
                EmitSignal(SignalName.SanityChanged, _sanity);
            }

            if (_sanity == 0.0f && oldSanity > 0.0f)
            {
                EmitSignal(SignalName.SanityReachedZero);
            }
        }
    }

    private float _moneyPLN = 0f;

    public float MoneyPLN
    {
        get => _moneyPLN; 
        set
        {
            if (_moneyPLN != value)
            {
                _moneyPLN = value;
                EmitSignal(SignalName.CurrencyChanged);
            }
        }
    }
    private float _blackMarketCurrency = 0f;

    public float BlackMarketCurrency
    {
        get => _blackMarketCurrency;
        set
        {
            if (_blackMarketCurrency != value)
            {
                _blackMarketCurrency = value;
                EmitSignal(SignalName.CurrencyChanged);
            }
        }
    }

    public List<Object> deskInventory = new List<Object>();

    public bool UsedFamilyPhotoToday = false;
    public bool IsDivorced = false;

    public void ProcessNewDay()
    {
        UsedFamilyPhotoToday = false;
    }
}
