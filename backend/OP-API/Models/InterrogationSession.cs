using System.Text.Json.Serialization;
using System.Threading;

namespace OP_API.Models
{
    public class InterrogationSession
    {
        public string SessionId { get; set; } = "";
        public CaseDefinition Case { get; set; } = new CaseDefinition();
        public InterrogationMetrics Metrics { get; set; } = new InterrogationMetrics();
        public TerminalState TerminalState { get; set; } = TerminalState.None;
        public bool IsClosed { get; set; }
        public string ActiveIntention { get; set; } = "";
        public HashSet<string> UnlockedFactIds { get; set; } = new();
        public HashSet<string> DiscussedTopics { get; set; } = new();
        public HashSet<string> RevealedClaimIds { get; set; } = new();
        public List<TurnHistoryEntry> Turns { get; set; } = new();
        public List<TurnDebugSnapshot> DebugHistory { get; set; } = new();
        public VerdictResponse? VerdictResult { get; set; }
        public SemaphoreSlim SyncLock { get; set; } = new(1, 1);
    }

    public class TurnHistoryEntry
    {
        [JsonPropertyName("turn_number")]
        public int TurnNumber { get; set; }
        [JsonPropertyName("player_input")]
        public string PlayerInput { get; set; } = "";
        [JsonPropertyName("suspect_dialogue")]
        public string SuspectDialogue { get; set; } = "";
        [JsonPropertyName("timestamp_utc")]
        public DateTimeOffset TimestampUtc { get; set; }
    }

    public class TurnDebugSnapshot
    {
        [JsonPropertyName("turn_number")]
        public int TurnNumber { get; set; }
        [JsonPropertyName("timestamp_utc")]
        public DateTimeOffset TimestampUtc { get; set; }
        [JsonPropertyName("system_prompt")]
        public string SystemPrompt { get; set; } = "";
        [JsonPropertyName("prompt_payload_json")]
        public string PromptPayloadJson { get; set; } = "";
        [JsonPropertyName("json_schema_json")]
        public string JsonSchemaJson { get; set; } = "";
        [JsonPropertyName("raw_llm_json")]
        public string RawLlmJson { get; set; } = "";
        [JsonPropertyName("parsed_response")]
        public SuspectResponse ParsedResponse { get; set; } = new();
        [JsonPropertyName("metrics_before")]
        public InterrogationMetrics MetricsBefore { get; set; } = new();
        [JsonPropertyName("metrics_after")]
        public InterrogationMetrics MetricsAfter { get; set; } = new();
        [JsonPropertyName("newly_unlocked_fact_ids")]
        public List<string> NewlyUnlockedFactIds { get; set; } = new();
        [JsonPropertyName("evidence_on_desk")]
        public EvidenceItem? EvidenceOnDesk { get; set; }
        [JsonPropertyName("response_time_seconds")]
        public double ResponseTimeSeconds { get; set; }

        /// <summary>Telemetria techniczna zwrocona przez serwer modelu AI (tokeny, finish_reason, szybkosc).</summary>
        [JsonPropertyName("llm_telemetry")]
        public LlmUsageTelemetry LlmTelemetry { get; set; } = new();

        /// <summary>Pelna surowa odpowiedz JSON zwrocona przez serwer AI (razem z usage i metadanymi).</summary>
        [JsonPropertyName("raw_provider_response_json")]
        public string RawProviderResponseJson { get; set; } = "";
    }

    /// <summary>
    /// Techniczne metadane i zuzycie tokenow zwrocone przez serwer LLM dla jednej tury.
    /// </summary>
    public class LlmUsageTelemetry
    {
        /// <summary>Liczba tokenow wyslanych w prompcie wejsciowym.</summary>
        [JsonPropertyName("prompt_tokens")]
        public int? PromptTokens { get; set; }

        /// <summary>Liczba tokenow wygenerowanych przez model w odpowiedzi.</summary>
        [JsonPropertyName("completion_tokens")]
        public int? CompletionTokens { get; set; }

        /// <summary>Laczna liczba zuzytych tokenow w tej turze.</summary>
        [JsonPropertyName("total_tokens")]
        public int? TotalTokens { get; set; }

        /// <summary>Dokladne ID modelu zgloszone przez serwer inferencji.</summary>
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>Powod zakonczenia generacji (np. stop albo length przy ucięciu limitu).</summary>
        [JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; }

        /// <summary>Predkosc generacji w tokenach na sekunde (jesli serwer zwraca timings).</summary>
        [JsonPropertyName("tokens_per_second")]
        public double? TokensPerSecond { get; set; }

        /// <summary>Czas przetwarzania promptu po stronie serwera w milisekundach.</summary>
        [JsonPropertyName("prompt_eval_ms")]
        public double? PromptEvalMs { get; set; }

        /// <summary>Czas generowania tokenow odpowiedzi po stronie serwera w milisekundach.</summary>
        [JsonPropertyName("completion_eval_ms")]
        public double? CompletionEvalMs { get; set; }
    }
}
