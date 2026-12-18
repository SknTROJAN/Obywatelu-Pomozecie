using System.Text.Json.Serialization;

namespace OP_API.Models;

/// <summary>Model nie wysyła jednego długiego stringa, tylko tnie swoje odpowiedzi na kawałki pod klikalne tropy.</summary>
public class DialogueSegment
{
    /// <summary>Kawałek tekstu, który model chce powiedzieć jako przesłuchiwany.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = "";

    /// <summary>Jeśli 'null', to zwykła gadka. Jeśli ma nazwę (np. claim_pkp_warsaw_truth), w tym zdaniu padł trop z puli sprawy i można go podświetlić w UI jako klikalny.</summary>
    [JsonPropertyName("claim_id")]
    public string? ClaimId { get; set; }
}

/// <summary>Roszczenie z puli sprawy ujawnione przez przesłuchiwanego w tej turze.</summary>
public class RevealedClaim
{
    /// <summary>ID roszczenia z puli claim_pool danej sprawy.</summary>
    [JsonPropertyName("claim_id")]
    public string ClaimId { get; set; } = "";

    /// <summary>Jak podejrzany podał ten trop (przyznał prawdę, skłamał albo wygadał się półsłówkiem).</summary>
    [JsonPropertyName("stance")]
    public ClaimStance Stance { get; set; }
}

/// <summary>Ściągawka dla kodu od modelu: ocena podejścia gracza i reakcji postaci (C# liczy z tego liczby).</summary>
public class SemanticAnalysis
{
    /// <summary>Jakim tonem i taktyką zagrał gracz w ostatnim pytaniu.</summary>
    [JsonPropertyName("player_approach")]
    public PlayerApproach PlayerApproach { get; set; }

    /// <summary>Jak emocjonalnie zareagował przesłuchiwany.</summary>
    [JsonPropertyName("suspect_reaction")]
    public SuspectReaction SuspectReaction { get; set; }

    /// <summary>Krótki tag tematu rozmowy (bez spacji) do śledzenia poruszonych wątków.</summary>
    [JsonPropertyName("topic_tag")]
    public string TopicTag { get; set; } = "";

    /// <summary>Nowa lub podtrzymana intencja BDI postaci na kolejne tury.</summary>
    [JsonPropertyName("bdi_intention_shift")]
    public string BdiIntentionShift { get; set; } = "";

    /// <summary>True, jeśli gracz próbował złamać rolę (prompt injection albo pytania spoza 1984 r.).</summary>
    [JsonPropertyName("out_of_character_attempt")]
    public bool OutOfCharacterAttempt { get; set; }

    /// <summary>Informacja od modelu, w jaki czuły punkt gracz trafił (pobierane z JSON-a sprawy albo "none").</summary>
    [JsonPropertyName("breakthrough_trigger")]
    public string BreakthroughTrigger { get; set; } = "none";

    /// <summary>Flaga od modelu mówiąca silnikowi, że postać właśnie psychicznie pęka i wyznaje prawdę.</summary>
    [JsonPropertyName("confession_ready")]
    public bool ConfessionReady { get; set; }
}

/// <summary>Pełna ustrukturyzowana odpowiedź modelu AI zwracana zgodnie ze ścisłym JSON Schema.</summary>
public class SuspectResponse
{
    /// <summary>Wypowiedź pocięta na segmenty dialogowe z opcjonalnym podpięciem pod claim_id.</summary>
    [JsonPropertyName("dialogue_segments")]
    public List<DialogueSegment> DialogueSegments { get; set; } = new();

    /// <summary>Lista tropów ujawnionych lub zagranych przez podejrzanego w tej turze.</summary>
    [JsonPropertyName("revealed_claims")]
    public List<RevealedClaim> RevealedClaims { get; set; } = new();

    /// <summary>Analiza psychologiczna tury dla silnika C#.</summary>
    [JsonPropertyName("semantic_analysis")]
    public SemanticAnalysis SemanticAnalysis { get; set; } = new();

    /// <summary>Wskazówka mimiki i zachowania podejrzanego dla grafiki w Godocie.</summary>
    [JsonPropertyName("visual_cue")]
    public VisualCue VisualCue { get; set; } = VisualCue.Calm;
}
