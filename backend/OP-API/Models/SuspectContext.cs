using System.Text.Json.Serialization;

namespace OP_API.Models
{
    /// <summary>
    /// Kontekst przesłuchania budowany po stronie C# i wysyłany wyłącznie do modelu AI.
    /// </summary>
    public class SuspectPromptPayload
    {
        [JsonPropertyName("info")]
        public string Info { get; set; } = "Wciel się w rolę przesłuchiwanego w pokoju przesłuchań Departamentu Bezpieczeństwa (DB) w PRS w 1984 roku.";

        [JsonPropertyName("case_number")]
        public string CaseNumber { get; set; } = "";

        [JsonPropertyName("suspect_id")]
        public string SuspectId { get; set; } = "";

        [JsonPropertyName("suspect")]
        public SuspectProfile Suspect { get; set; } = new();

        [JsonPropertyName("speech_style")]
        public string SpeechStyle { get; set; } = "";

        [JsonPropertyName("interrogation_notes")]
        public string InterrogationNotes { get; set; } = "";

        [JsonPropertyName("bdi_state")]
        public BdiPromptState BdiState { get; set; } = new();

        [JsonPropertyName("evidence_on_desk")]
        public EvidenceItem? EvidenceOnDesk { get; set; }

        [JsonPropertyName("earlier_summary")]
        public string? EarlierSummary { get; set; }

        [JsonPropertyName("conversation_history")]
        public List<TurnHistoryEntry> ConversationHistory { get; set; } = new();

        [JsonPropertyName("player_input")]
        public string PlayerInput { get; set; } = "";
    }

    /// <summary>
    /// Warstwowy stan BDI przesłuchiwanego przekazywany modelowi AI w danej turze.
    /// </summary>
    public class BdiPromptState
    {
        [JsonPropertyName("available_facts")]
        public List<PublicFact> AvailableFacts { get; set; } = new();

        [JsonPropertyName("available_claims")]
        public List<ActorClaimOption> AvailableClaims { get; set; } = new();

        [JsonPropertyName("desires")]
        public List<string> Desires { get; set; } = new();

        [JsonPropertyName("active_intention")]
        public string ActiveIntention { get; set; } = "";

        [JsonPropertyName("patience_state")]
        public string PatienceState { get; set; } = "";

        [JsonPropertyName("stress_state")]
        public string StressState { get; set; } = "";

        [JsonPropertyName("trust_state")]
        public string TrustState { get; set; } = "";

        [JsonPropertyName("breakthrough_ready")]
        public bool BreakthroughReady { get; set; }

        [JsonPropertyName("discussed_topics")]
        public List<string> DiscussedTopics { get; set; } = new();
    }

    /// <summary>
    /// Dostępne dla aktora roszczenie z puli sprawy (bez ujawniania tajnych faktów przed czasem).
    /// </summary>
    public class ActorClaimOption
    {
        [JsonPropertyName("claim_id")]
        public string ClaimId { get; set; } = "";

        [JsonPropertyName("actor_knows_as")]
        public ActorKnowsAs ActorKnowsAs { get; set; }

        [JsonPropertyName("summary")]
        public string Summary { get; set; } = "";
    }
}