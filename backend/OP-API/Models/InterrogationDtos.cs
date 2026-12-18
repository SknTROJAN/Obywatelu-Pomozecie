using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OP_API.Models
{
    /// <summary>
    /// Podstawowe metadane sprawy wyświetlane na liście wyboru przed startem sesji.
    /// </summary>
    public class CaseSummaryDto
    {
        /// <summary>Unikalny identyfikator pliku sprawy (np. 01_Marek_Nowak).</summary>
        [JsonPropertyName("case_id")]
        public string CaseId { get; set; } = "";

        /// <summary>Numer teczki widoczny na dokumentach (np. 14/84).</summary>
        [JsonPropertyName("case_number")]
        public string CaseNumber { get; set; } = "";

        /// <summary>Krótki tytuł sprawy.</summary>
        [JsonPropertyName("case_title")]
        public string CaseTitle { get; set; } = "";
    }

    /// <summary>
    /// Dane startowe nowej sesji przesłuchania zwracane klientowi (bez tajnych pól sprawy).
    /// </summary>
    public class InitialContextResponse
    {
        /// <summary>Unikalny identyfikator aktywnej sesji przesłuchania.</summary>
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Jawna teczka sprawy z danymi podejrzanego i dowodami rzeczowymi.</summary>
        [JsonPropertyName("dossier")]
        public PublicDossier Dossier { get; set; } = new();

        /// <summary>Aktualne liczniki cierpliwości, stresu i zaufania (0-100).</summary>
        [JsonPropertyName("metrics")]
        public InterrogationMetrics Metrics { get; set; } = new();

        /// <summary>Aktualny stan zakończenia rozmowy.</summary>
        [JsonPropertyName("terminal_state")]
        public TerminalState TerminalState { get; set; } = TerminalState.None;

        /// <summary>Czy przesłuchanie zostało już zamknięte stanem końcowym.</summary>
        [JsonPropertyName("is_closed")]
        public bool IsClosed { get; set; }
    }

    /// <summary>
    /// Żądanie wykonania pojedynczej tury rozmowy wysłane przez gracza.
    /// </summary>
    public class InterrogationTurnRequest
    {
        /// <summary>Identyfikator aktywnej sesji przesłuchania.</summary>
        [Required]
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Wypowiedź lub pytanie wpisane przez gracza.</summary>
        [Required]
        [MinLength(1)]
        [JsonPropertyName("player_input")]
        public string PlayerInput { get; set; } = "";

        /// <summary>Opcjonalne ID przedmiotu dowodowego położonego w tej turze na biurku.</summary>
        [JsonPropertyName("evidence_item_id")]
        public string? EvidenceItemId { get; set; }
    }

    /// <summary>
    /// Skrócone dane diagnostyczne pojedynczej tury wyświetlane w rozwijanym panelu testera.
    /// </summary>
    public class TurnDebugSummaryDto
    {
        /// <summary>Jakościowa analiza wypowiedzi gracza i reakcji podejrzanego od AI.</summary>
        [JsonPropertyName("semantic_analysis")]
        public SemanticAnalysis SemanticAnalysis { get; set; } = new();

        /// <summary>Aktualna intencja BDI przesłuchiwanego po zakończeniu tury.</summary>
        [JsonPropertyName("active_intention")]
        public string ActiveIntention { get; set; } = "";

        /// <summary>Identyfikatory sekretnych faktów odblokowanych w tej turze przez silnik C#.</summary>
        [JsonPropertyName("newly_unlocked_fact_ids")]
        public List<string> NewlyUnlockedFactIds { get; set; } = new();

        /// <summary>Zserializowany kontekst JSON wysłany do modelu AI w tej turze.</summary>
        [JsonPropertyName("prompt_payload_json")]
        public string PromptPayloadJson { get; set; } = "";

        /// <summary>Przedmiot dowodowy leżący na biurku podczas tej tury (jeśli wskazano).</summary>
        [JsonPropertyName("evidence_on_desk")]
        public EvidenceItem? EvidenceOnDesk { get; set; }

        /// <summary>Dane techniczne od modelu AI: zuzycie tokenow, finish_reason, nazwa modelu i szybkosc generacji.</summary>
        [JsonPropertyName("llm_telemetry")]
        public LlmUsageTelemetry LlmTelemetry { get; set; } = new();
    }

    /// <summary>
    /// Odpowiedź serwera po przetworzeniu jednej tury przesłuchania.
    /// </summary>
    public class InterrogationTurnResponse
    {
        /// <summary>Identyfikator aktywnej sesji przesłuchania.</summary>
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Numer porządkowy wykonanej tury.</summary>
        [JsonPropertyName("turn_number")]
        public int TurnNumber { get; set; }

        /// <summary>Pełna wypowiedź przesłuchiwanego sklejona z segmentów dialogowych.</summary>
        [JsonPropertyName("dialogue_text")]
        public string DialogueText { get; set; } = "";

        /// <summary>Wypowiedź podzielona na segmenty, z których część może być przypięta do roszczenia (claim_id).</summary>
        [JsonPropertyName("dialogue_segments")]
        public List<DialogueSegment> DialogueSegments { get; set; } = new();

        /// <summary>Roszczenia ujawnione lub zagrane przez podejrzanego w tej turze.</summary>
        [JsonPropertyName("revealed_claims")]
        public List<RevealedClaim> RevealedClaims { get; set; } = new();

        /// <summary>Zaktualizowane liczniki cierpliwości, stresu i zaufania (0-100).</summary>
        [JsonPropertyName("metrics")]
        public InterrogationMetrics Metrics { get; set; } = new();

        /// <summary>Aktualny stan końcowy po przeliczeniu tury w silniku C#.</summary>
        [JsonPropertyName("terminal_state")]
        public TerminalState TerminalState { get; set; } = TerminalState.None;

        /// <summary>Czy po tej turze dalsza rozmowa została zablokowana (należy wydać werdykt).</summary>
        [JsonPropertyName("is_closed")]
        public bool IsClosed { get; set; }

        /// <summary>Liczba sekretnych faktów odblokowanych w trakcie tej tury.</summary>
        [JsonPropertyName("newly_unlocked_facts_count")]
        public int NewlyUnlockedFactsCount { get; set; }

        /// <summary>Wskazówka mimiki i zachowania podejrzanego dla warstwy graficznej.</summary>
        [JsonPropertyName("visual_cue")]
        public VisualCue VisualCue { get; set; }

        /// <summary>Szczegóły diagnostyczne tury pod rozwijany panel w testerze.</summary>
        [JsonPropertyName("turn_debug")]
        public TurnDebugSummaryDto TurnDebug { get; set; } = new();

        /// <summary>Czas odpowiedzi modelu AI w sekundach.</summary>
        [JsonPropertyName("response_time_seconds")]
        public double ResponseTimeSeconds { get; set; }
    }

    /// <summary>
    /// Żądanie zamknięcia sprawy i oceny wybranej pieczęci werdyktu.
    /// </summary>
    public class VerdictRequest
    {
        /// <summary>Identyfikator sesji przesłuchania.</summary>
        [Required]
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Wybrana przez gracza jedna z czterech pieczęci werdyktu.</summary>
        [JsonPropertyName("selected_verdict")]
        public VerdictType SelectedVerdict { get; set; }

        /// <summary>Identyfikatory roszczeń (claim_id) zebranych i zaznaczonych przez gracza.</summary>
        [JsonPropertyName("marked_claim_ids")]
        public List<string> MarkedClaimIds { get; set; } = new();
    }

    /// <summary>
    /// Podsumowanie konsekwencji końcowego werdyktu gracza dla fabuły, frakcji i raportu.
    /// </summary>
    public class VerdictResponse
    {
        /// <summary>Identyfikator zakończonej sesji.</summary>
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Werdykt wybrany przez gracza.</summary>
        [JsonPropertyName("selected_verdict")]
        public VerdictType SelectedVerdict { get; set; }

        /// <summary>Czy werdykt pokrywa się z faktyczną prawdą sprawy.</summary>
        [JsonPropertyName("matches_case_truth")]
        public bool MatchesCaseTruth { get; set; }

        /// <summary>Czy werdykt spełnia odgórny rozkaz przełożonego lub linii partii.</summary>
        [JsonPropertyName("matches_party_order")]
        public bool MatchesPartyOrder { get; set; }

        /// <summary>Czy gracz zaznaczył wszystkie wymagane roszczenia dowodowe sprawy.</summary>
        [JsonPropertyName("evidence_complete")]
        public bool EvidenceComplete { get; set; }

        /// <summary>Zmiana relacji z partią i przełożonym po tym werdykcie.</summary>
        [JsonPropertyName("party_delta")]
        public int PartyDelta { get; set; }

        /// <summary>Zmiana relacji z podziemiem opozycyjnym po tym werdykcie.</summary>
        [JsonPropertyName("underground_delta")]
        public int UndergroundDelta { get; set; }

        /// <summary>Wpływ wybranej decyzji na psychikę (sanity) oficera.</summary>
        [JsonPropertyName("sanity_delta")]
        public int SanityDelta { get; set; }

        /// <summary>Czy w trakcie przesłuchania udało się złamać podejrzanego (stan Breakdown).</summary>
        [JsonPropertyName("breakdown_achieved")]
        public bool BreakdownAchieved { get; set; }

        /// <summary>Stan końcowy przesłuchania w chwili wydania werdyktu.</summary>
        [JsonPropertyName("final_terminal_state")]
        public TerminalState FinalTerminalState { get; set; }

        /// <summary>Wymagane roszczenia ze sprawy poprawnie wyłapane przez gracza.</summary>
        [JsonPropertyName("matched_required_claims")]
        public List<string> MatchedRequiredClaims { get; set; } = new();

        /// <summary>Wymagane roszczenia ze sprawy pominięte przez gracza.</summary>
        [JsonPropertyName("missed_required_claims")]
        public List<string> MissedRequiredClaims { get; set; } = new();

        /// <summary>Kłamstwa z puli sprawy wychwycone przez gracza.</summary>
        [JsonPropertyName("caught_lies")]
        public List<string> CaughtLies { get; set; } = new();

        /// <summary>Kłamstwa z puli sprawy niewychwycone przez gracza.</summary>
        [JsonPropertyName("missed_lies")]
        public List<string> MissedLies { get; set; } = new();

        /// <summary>Narracyjny opis konsekwencji wybranej ścieżki i kompletności raportu.</summary>
        [JsonPropertyName("evaluation_summary")]
        public string EvaluationSummary { get; set; } = "";
    }

    /// <summary>
    /// Pełny zrzut sesji eksportowany do pliku JSON na potrzeby debugowania i analizy promptów.
    /// </summary>
    public class SessionExportDto
    {
        /// <summary>Identyfikator eksportowanej sesji.</summary>
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = "";

        /// <summary>Identyfikator sprawy.</summary>
        [JsonPropertyName("case_id")]
        public string CaseId { get; set; } = "";

        /// <summary>Numer teczki sprawy.</summary>
        [JsonPropertyName("case_number")]
        public string CaseNumber { get; set; } = "";

        /// <summary>Tytuł sprawy.</summary>
        [JsonPropertyName("case_title")]
        public string CaseTitle { get; set; } = "";

        /// <summary>Znacznik czasu wygenerowania eksportu (UTC).</summary>
        [JsonPropertyName("exported_at_utc")]
        public DateTimeOffset ExportedAtUtc { get; set; }

        /// <summary>Końcowe wartości liczników cierpliwości, stresu i zaufania.</summary>
        [JsonPropertyName("final_metrics")]
        public InterrogationMetrics FinalMetrics { get; set; } = new();

        /// <summary>Końcowy stan przesłuchania.</summary>
        [JsonPropertyName("terminal_state")]
        public TerminalState TerminalState { get; set; }

        /// <summary>Czy sesja jest zamknięta.</summary>
        [JsonPropertyName("is_closed")]
        public bool IsClosed { get; set; }

        /// <summary>Wynik oceny werdyktu (jeśli został już wydany).</summary>
        [JsonPropertyName("verdict_result")]
        public VerdictResponse? VerdictResult { get; set; }

        /// <summary>Pełna historia wszystkich tur wraz z promptami, schematem JSON i surowymi odpowiedziami AI.</summary>
        [JsonPropertyName("turns")]
        public List<TurnDebugSnapshot> Turns { get; set; } = new();
    }
}