using System.Text.Json.Serialization;

namespace OP_API.Models
{
    /// <summary>
    /// Pełna definicja sprawy wczytywana z pliku JSON w folderze Data/Cases.
    /// </summary>
    public class CaseDefinition
    {
        [JsonPropertyName("public_dossier")]
        public PublicDossier PublicDossier { get; set; } = new();
        [JsonPropertyName("actor_context")]
        public ActorContext ActorContext { get; set; } = new();
        [JsonPropertyName("case_truth")]
        public CaseTruth CaseTruth { get; set; } = new();
    }

    /// <summary>
    /// Jawna teczka sprawy widoczna dla gracza na starcie przesłuchania.
    /// </summary>
    public class PublicDossier
    {
        [JsonPropertyName("case_id")]
        public string CaseId { get; set; } = "";
        [JsonPropertyName("case_number")]
        public string CaseNumber { get; set; } = "";
        [JsonPropertyName("case_title")]
        public string CaseTitle { get; set; } = "";
        [JsonPropertyName("telefax_brief")]
        public string TelefaxBrief { get; set; } = "";
        [JsonPropertyName("party_order")]
        public string PartyOrder { get; set; } = "";
        [JsonPropertyName("suspect")]
        public SuspectProfile Suspect { get; set; } = new();
        [JsonPropertyName("initial_metrics")]
        public InterrogationMetrics InitialMetrics { get; set; } = new();
        [JsonPropertyName("evidence_items")]
        public List<EvidenceItem> EvidenceItems { get; set; } = new();
    }

    /// <summary>
    /// Publiczny profil podejrzanego z akt osobowych.
    /// </summary>
    public class SuspectProfile
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
        [JsonPropertyName("surname")]
        public string Surname { get; set; } = "";
        [JsonPropertyName("alias")]
        public string Alias { get; set; } = "";
        [JsonPropertyName("age")]
        public int Age { get; set; } = 0;
        [JsonPropertyName("social_status")]
        public string SocialStatus { get; set; } = "";
        [JsonPropertyName("description")]
        public string Description { get; set; } = "";
        [JsonPropertyName("military_record")]
        public string MilitaryRecord { get; set; } = "";
        [JsonPropertyName("police_record")]
        public string PoliceRecord { get; set; } = "";
        [JsonPropertyName("family_notes")]
        public string FamilyNotes { get; set; } = "";
        [JsonPropertyName("known_vices")]
        public List<string> KnownVices { get; set; } = new();
    }

    /// <summary>
    /// Przedmiot dowodowy ze sprawy, który gracz może położyć na biurku przed przesłuchiwanym.
    /// </summary>
    public class EvidenceItem
    {
        [JsonPropertyName("item_id")]
        public string ItemId { get; set; } = "";
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
        [JsonPropertyName("description")]
        public string Description { get; set; } = "";
    }

    /// <summary>
    /// Liczniki stanu psychicznego przesłuchiwanego w skali 0-100.
    /// </summary>
    public class InterrogationMetrics
    {
        [JsonPropertyName("patience")]
        public int Patience { get; set; }
        [JsonPropertyName("stress")]
        public int Stress { get; set; }
        [JsonPropertyName("trust")]
        public int Trust { get; set; }
    }

    /// <summary>
    /// Tajna sekcja aktora AI: sposób mówienia, cele oraz fakty jawne i zablokowane.
    /// </summary>
    public class ActorContext
    {
        [JsonPropertyName("speech_style")]
        public string SpeechStyle { get; set; } = "";
        [JsonPropertyName("interrogation_notes")]
        public string InterrogationNotes { get; set; } = "";
        [JsonPropertyName("desires")]
        public List<string> Desires { get; set; } = new();
        [JsonPropertyName("initial_intention")]
        public string InitialIntention { get; set; } = "";
        [JsonPropertyName("public_facts")]
        public List<PublicFact> PublicFacts { get; set; } = new();
        [JsonPropertyName("locked_facts")]
        public List<LockedFact> LockedFacts { get; set; } = new();
    }

    /// <summary>
    /// Fakt znany podejrzanemu od początku przesłuchania.
    /// </summary>
    public class PublicFact
    {
        [JsonPropertyName("fact_id")]
        public string FactId { get; set; } = "";
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";
    }

    /// <summary>
    /// Sekretny fakt odblokowywany dopiero po spełnieniu warunku w silniku C#.
    /// </summary>
    public class LockedFact
    {
        [JsonPropertyName("fact_id")]
        public string FactId { get; set; } = "";
        [JsonPropertyName("text")]
        public string Text { get; set; } = "";
        [JsonPropertyName("unlock_condition")]
        public UnlockCondition UnlockCondition { get; set; } = new();
    }

    /// <summary>
    /// Warunki odblokowania sekretnego faktu.
    /// </summary>
    public class UnlockCondition
    {
        [JsonPropertyName("min_stress")]
        public int? MinStress { get; set; }
        [JsonPropertyName("min_trust")]
        public int? MinTrust { get; set; }
        [JsonPropertyName("max_patience")]
        public int? MaxPatience { get; set; }
        [JsonPropertyName("required_topics")]
        public List<string> RequiredTopics { get; set; } = new();
        [JsonPropertyName("required_evidence_id")]
        public string? RequiredEvidenceId { get; set; }
        [JsonPropertyName("unlock_mode")]
        public UnlockMode UnlockMode { get; set; } = UnlockMode.Any;
        [JsonPropertyName("accepted_triggers")]
        public List<string> AcceptedTriggers { get; set; } = new();
        [JsonPropertyName("prerequisite_fact_ids")]
        public List<string> PrerequisiteFactIds { get; set; } = new();
    }

    /// <summary>
    /// Tajna prawda sprawy dla silnika C# (werdykt, wymagane roszczenia i pula twierdzeń).
    /// </summary>
    public class CaseTruth
    {
        [JsonPropertyName("verdict_outcomes")]
        public Dictionary<VerdictType, VerdictOutcomeRule> VerdictOutcomes { get; set; } = new();
        [JsonPropertyName("required_claim_ids")]
        public List<string> RequiredClaimIds { get; set; } = new();
        [JsonPropertyName("breakdown_condition")]
        public BreakdownCondition BreakdownCondition { get; set; } = new();
        [JsonPropertyName("claim_pool")]
        public List<CaseClaim> ClaimPool { get; set; } = new();
    }

    /// <summary>
    /// Warunek osiągnięcia stanu sukcesu (załamania podejrzanego).
    /// </summary>
    public class BreakdownCondition
    {
        [JsonPropertyName("min_revealed_required_claims")]
        public int MinRevealedRequiredClaims { get; set; }
        [JsonPropertyName("min_stress")]
        public int? MinStress { get; set; }
        [JsonPropertyName("min_trust")]
        public int? MinTrust { get; set; }
    }

    /// <summary>
    /// Pojedyncze roszczenie (prawda lub kłamstwo) z puli sprawy do wyłapania w rozmowie.
    /// </summary>
    public class CaseClaim
    {
        [JsonPropertyName("claim_id")]
        public string ClaimId { get; set; } = "";
        [JsonPropertyName("type")]
        public ClaimType Type { get; set; }
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = "";
        [JsonPropertyName("actor_knows_as")]
        public ActorKnowsAs ActorKnowsAs { get; set; }
        [JsonPropertyName("related_fact_id")]
        public string? RelatedFactId { get; set; }
    }

    /// <summary>
    /// Skutki wyboru konkretnej pieczęci werdyktu dla prawdy sprawy, frakcji i psychiki gracza.
    /// </summary>
    public class VerdictOutcomeRule
    {
        [JsonPropertyName("matches_truth")]
        public bool MatchesTruth { get; set; }
        [JsonPropertyName("matches_party_order")]
        public bool MatchesPartyOrder { get; set; }
        [JsonPropertyName("party_delta")]
        public int PartyDelta { get; set; }
        [JsonPropertyName("underground_delta")]
        public int UndergroundDelta { get; set; }
        [JsonPropertyName("sanity_delta")]
        public int SanityDelta { get; set; }
        [JsonPropertyName("full_evidence_summary")]
        public string FullEvidenceSummary { get; set; } = "";
        [JsonPropertyName("incomplete_evidence_summary")]
        public string IncompleteEvidenceSummary { get; set; } = "";

    }
}
