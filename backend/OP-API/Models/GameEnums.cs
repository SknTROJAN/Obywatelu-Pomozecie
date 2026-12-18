using System.Text.Json.Serialization;


namespace OP_API.Models
{
    /// <summary>
    /// Końcowy werdykt zamykający przesłuchanie (jedna z czterech decyzji z GDD)
    /// </summary>
    public enum VerdictType
    {
        [JsonStringEnumMemberName("release_side_door")]
        ReleaseSideDoor,
        [JsonStringEnumMemberName("drop_case")]
        DropCase,
        [JsonStringEnumMemberName("further_surveillance")]
        FurtherSurveillance,
        [JsonStringEnumMemberName("guilty")]
        Guilty

    }

    /// <summary>
    /// Określa, czy dane roszczenie z puli sprawy jest prawdą, czy kłamstwem przesłuchiwanego.
    /// </summary>
    public enum ClaimType
    {
        [JsonStringEnumMemberName("truth")]
        Truth,
        [JsonStringEnumMemberName("lie")]
        Lie
    }

    /// <summary>
    /// Sposób, w jaki model AI ma odgrywać dane roszczenie w dialogu (jako prawdę albo własną przykrywkę).
    /// </summary>
    public enum ActorKnowsAs
    {
        [JsonStringEnumMemberName("truth")]
        Truth,
        [JsonStringEnumMemberName("cover_story")]
        CoverStory
    }

    /// <summary>
    /// Aktualny status przesłuchania: rozmowa w toku, stan sukcesu(załamanie) albo jeden z trzech stanów awaryjnych.
    /// </summary>
    public enum TerminalState
    {
        [JsonStringEnumMemberName("none")]
        None,
        [JsonStringEnumMemberName("breakdown")]
        Breakdown,
        [JsonStringEnumMemberName("panic")]
        Panic,
        [JsonStringEnumMemberName("shut_down")]
        ShutDown,
        [JsonStringEnumMemberName("fainted")]
        Fainted
    }

    /// <summary>
    /// Klasyfikacja tonu i taktyki gracza w ostatniej wiadomości, rozpoznana przez AI.
    /// </summary>
    public enum PlayerApproach
    {
        [JsonStringEnumMemberName("empathetic")]
        Empathetic,
        [JsonStringEnumMemberName("neutral")]
        Neutral,
        [JsonStringEnumMemberName("authoritative")]
        Authoritative,
        [JsonStringEnumMemberName("aggressive")]
        Aggressive,
        [JsonStringEnumMemberName("manipulative")]
        Manipulative,
        [JsonStringEnumMemberName("out_of_era_or_injection")]
        OutOfEraOrInjection
    }

    /// <summary>
    /// Reakcja emocjonalna przesłuchiwanego na wiadomość gracza, zwrócona przez AI.
    /// </summary>
    public enum SuspectReaction
    {
        [JsonStringEnumMemberName("cooperative")]
        Cooperative,
        [JsonStringEnumMemberName("evasive")]
        Evasive,
        [JsonStringEnumMemberName("defensive")]
        Defensive,
        [JsonStringEnumMemberName("shaken")]
        Shaken,
        [JsonStringEnumMemberName("panicked")]
        Panicked,
        [JsonStringEnumMemberName("hostile")]
        Hostile,
        [JsonStringEnumMemberName("shutting_down")]
        ShuttingDown
    }

    /// <summary>
    /// Wskazówka wizualna mimiki i stanu fizycznego podejrzanego dla warstwy graficznej gry.
    /// </summary>
    public enum VisualCue
    {
        [JsonStringEnumMemberName("calm")]
        Calm,
        [JsonStringEnumMemberName("nervous")]
        Nervous,
        [JsonStringEnumMemberName("sweating")]
        Sweating,
        [JsonStringEnumMemberName("angry")]
        Angry,
        [JsonStringEnumMemberName("defensive")]
        Defensive,
        [JsonStringEnumMemberName("broken")]
        Broken,
        [JsonStringEnumMemberName("fainting")]
        Fainting
    }

    /// <summary>
    /// Sposób, w jaki przesłuchiwany odniósł się do ujawnionego roszczenia w tej konkretnej wypowiedzi.
    /// </summary>
    public enum ClaimStance
    {
        [JsonStringEnumMemberName("admitted_truth")]
        AdmittedTruth,
        [JsonStringEnumMemberName("told_lie")]
        ToldLie,
        [JsonStringEnumMemberName("partial_slip")]
        PartialSlip
    }

    /// <summary>
    /// Tryb sprawdzania warunków odblokowania tajnego faktu (dowolny warunek albo wszystkie naraz).
    /// </summary>
    public enum UnlockMode
    {
        [JsonStringEnumMemberName("any")]
        Any,
        [JsonStringEnumMemberName("all")]
        All
    }
}
