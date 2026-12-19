## `PlayerState`

Klasa (`Node`) przechowująca stan bohatera: poziom psychiki, waluty, listę przedmiotów w szufladzie oraz flagi dzienne i stanu cywilnego.

### Enum
* `sanityLevel` – stany psychiki: `Stable`, `Strained`, `Paranoid`, `Delusional`, `Broken` *(zadeklarowany, obecnie bez logiki wyliczania w tej klasie)*.

### Pola i właściwości
* `Sanity` (`float`, domyślnie `100f`) – wartość psychiki ograniczana do zakresu `0.0–100.0` (`Mathf.Clamp`). Emituje `SanityChanged` przy zmianie oraz `SanityReachedZero` przy spadku z wartości `> 0` do `0`.
* `MoneyPLN` (`float`, domyślnie `0f`) – waluta w PLN; zmiana wartości emituje `CurrencyChanged`.
* `BlackMarketCurrency` (`float`, domyślnie `0f`) – waluta czarnorynkowa; zmiana wartości emituje `CurrencyChanged`.
* `deskInventory` (`List<Object>`) – lista przedmiotów w szufladzie.
* `UsedFamilyPhotoToday` (`bool`, domyślnie `false`) – flaga użycia zdjęcia rodzinnego w bieżącym dniu.
* `IsDivorced` (`bool`, domyślnie `false`) – flaga rozwodu.

### Sygnały
* `SanityChanged(float newSanity)` – emitowany po zmianie `Sanity`.
* `SanityReachedZero()` – emitowany przy spadku `Sanity` do `0`.
* `CurrencyChanged()` – emitowany po zmianie `MoneyPLN` lub `BlackMarketCurrency`.
* `DrawerUpdated()` – sygnał aktualizacji szuflady *(zadeklarowany, obecnie nieemitowany w klasie)*.

### Metody
* `ProcessNewDay()` – resetuje `UsedFamilyPhotoToday` do `false`.
