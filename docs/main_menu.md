# Menu główne: gdzie co leży i jak podmienić grafikę

Menu jest na **placeholderach**. Cały wygląd da się wymienić w edytorze Godota, **bez dotykania kodu**.

## Pliki

| Co | Gdzie |
|---|---|
| Scena menu | `project/Scenes/UI/main_menu.tscn` |
| Wygląd (przyciski, czcionki, kolory, tytuł, wersja) | `project/Assets/main_menu_theme.tres` |
| Tło (placeholder) | `project/Assets/menu_bg_placeholder.jpg` |
| Logika przycisków (tylko dla programistów) | `project/Scripts/UI/MainMenu.cs` |

Każdy węzeł w scenie ma opis: najedź na niego w drzewie sceny i pokaże się podpowiedź, co to jest i co można podmienić.

## Jak podmienić

- **Tło:** zaznacz węzeł `Background`, a w inspektorze w polu *Texture* przeciągnij nową grafikę (1920×1080). Sama się dopasuje do ekranu.
  Finalny plik nazwij bez `_placeholder` (np. `menu_bg.png`), a stary placeholder usuń.
- **Przyciski:** otwórz `main_menu_theme.tres`, potem typ **Button**. Style `normal` / `hover` / `pressed` / `focus` (możesz dać StyleBoxTexture z własną grafiką),
  kolory tekstu i rozmiar czcionki. Zmiana działa od razu na wszystkie 4 przyciski.
- **Kolorowe ramki przycisków:** w `main_menu_theme.tres` typy **OrangeButton** (Start), **BlueButton** (Settings), **RedButton** (Exit),
  styl `normal`. Credits używa zwykłego stylu **Button**. Który przycisk ma który kolor: pole *Theme Type Variation* na przycisku.
- **Tytuł:** w `main_menu_theme.tres` typ **TitleLabel**: czcionka, rozmiar, kolor, obrys, cień.
  Jak będzie logo, węzeł `Title` można zamienić na `TextureRect`.
- **Napis z wersją:** w `main_menu_theme.tres` typ **VersionLabel**.
- **Czcionka dla całego menu:** w `main_menu_theme.tres` pole *Default Font*.
- **Odstępy:** węzeł `Content` (tytuł ↔ przyciski) i `Buttons` (między przyciskami), *Theme Overrides → Constants → Separation*.
- **Rozmiar przycisków:** każdy przycisk, pole *Custom Minimum Size* (teraz 360×64).

## Czego nie ruszać

- **Nazw węzłów** `StartButton`, `SettingsButton`, `CreditsButton`, `ExitButton`, bo kod ich szuka. Przesuwać w drzewie można.
- Kontenerów `Center` / `Content` / `Buttons`: to one trzymają wszystko na środku. Nie ustawiajcie pozycji ręcznie.

## Podgląd

Otwórz `main_menu.tscn` i wciśnij **F6** (uruchom bieżącą scenę) albo **F5** (menu jest sceną startową gry).

## Co jeszcze nie działa (placeholdery logiki)

- **Start:** scenę gry ustawia się w inspektorze węzła `MainMenu`, w polu *Game Scene Path*. Na razie pusta, więc tylko komunikat w konsoli.
- **Settings:** komunikat w konsoli (ekran ustawień: zadanie #10).
- **Credits:** komunikat w konsoli (ekran autorów: później).
