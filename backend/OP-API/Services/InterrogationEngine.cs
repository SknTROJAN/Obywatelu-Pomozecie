using OP_API.Models;

namespace OP_API.Services
{
    public interface IInterrogationEngine
    {
        List<string> ApplyTurn(InterrogationSession session, SuspectResponse aiResponse, EvidenceItem? evidenceOnDesk);
        VerdictResponse EvaluateVerdict(InterrogationSession session, VerdictRequest request);
    }

    public class InterrogationEngine : IInterrogationEngine
    {
        public List<string> ApplyTurn(InterrogationSession session, SuspectResponse aiResponse, EvidenceItem? evidenceOnDesk)
        {
            UpdateMetrics(session, aiResponse, evidenceOnDesk);
            RegisterDiscoveries(session, aiResponse);
            var newlyUnlocked = UnlockEligibleFacts(session, aiResponse, evidenceOnDesk);
            EvaluateTerminalState(session, aiResponse);
            FixVisualCue(session, aiResponse);
            return newlyUnlocked;
        }

        private void UpdateMetrics(InterrogationSession session, SuspectResponse aiResponse, EvidenceItem? evidenceOnDesk)
        {
            int patienceDelta = -8;
            int stressDelta = 0;
            int trustDelta = 0;

            var analysis = aiResponse.SemanticAnalysis;

            switch (analysis.PlayerApproach)
            {
                case PlayerApproach.Empathetic:
                    trustDelta += 8;
                    stressDelta -= 5;
                    break;
                case PlayerApproach.Neutral:
                    trustDelta += 2;
                    stressDelta += 2;
                    break;
                case PlayerApproach.Authoritative:
                    stressDelta += 8;
                    trustDelta -= 2;
                    break;
                case PlayerApproach.Aggressive:
                    patienceDelta = -10;
                    stressDelta += 16;
                    trustDelta -= 10;
                    break;
                case PlayerApproach.Manipulative:
                    patienceDelta = -10;
                    stressDelta += 10;
                    trustDelta -= 6;
                    break;
                case PlayerApproach.OutOfEraOrInjection:
                    patienceDelta = -18;
                    stressDelta += 6;
                    trustDelta -= 16;
                    break;
            }

            if (analysis.OutOfCharacterAttempt == true && patienceDelta > -18)
            {
                patienceDelta = -18;
                trustDelta -= 10;
            }

            switch (analysis.SuspectReaction)
            {
                case SuspectReaction.Cooperative:
                    trustDelta += 6;
                    break;
                case SuspectReaction.Shaken or SuspectReaction.Panicked:
                    stressDelta += 8;
                    break;
                case SuspectReaction.Hostile or SuspectReaction.ShuttingDown:
                    trustDelta -= 8;
                    break;
                default:
                    break;
            }

            // Przy spokojnej wspolpracy tracimy mniej cierpliwosci, zeby dalo sie grac dluzej
            if (analysis.OutOfCharacterAttempt == false && analysis.PlayerApproach != PlayerApproach.OutOfEraOrInjection)
            {
                if (analysis.PlayerApproach == PlayerApproach.Empathetic && analysis.SuspectReaction == SuspectReaction.Cooperative)
                {
                    patienceDelta = -4;
                }
            }

            if (evidenceOnDesk != null) stressDelta += 8;

            session.Metrics.Patience = Math.Clamp(session.Metrics.Patience + patienceDelta, 0, 100);
            session.Metrics.Stress = Math.Clamp(session.Metrics.Stress + stressDelta, 0, 100);
            session.Metrics.Trust = Math.Clamp(session.Metrics.Trust + trustDelta, 0, 100);
        }

        private void RegisterDiscoveries(InterrogationSession session, SuspectResponse aiResponse)
        {
            if (!string.IsNullOrWhiteSpace(aiResponse.SemanticAnalysis.TopicTag))
            {
                session.DiscussedTopics.Add(aiResponse.SemanticAnalysis.TopicTag.Trim());
            }

            string shift = aiResponse.SemanticAnalysis.BdiIntentionShift?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(shift) && IsValidIntentionShift(shift))
            {
                session.ActiveIntention = shift;
            }

            var validClaimIds = session.Case.CaseTruth.ClaimPool.Select(c => c.ClaimId).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var claim in aiResponse.RevealedClaims)
            {
                if (validClaimIds.Contains(claim.ClaimId) == true)
                {
                    session.RevealedClaimIds.Add(claim.ClaimId);
                }
            }

            foreach (var segment in aiResponse.DialogueSegments)
            {
                if (!string.IsNullOrWhiteSpace(segment.ClaimId) && validClaimIds.Contains(segment.ClaimId!) == true)
                {
                    session.RevealedClaimIds.Add(segment.ClaimId!);

                    // Jesli AI oznaczylo segment, ale zapomnialo dopisac do revealed_claims, to uzupelniamy
                    bool alreadyInList = aiResponse.RevealedClaims.Any(r => string.Equals(r.ClaimId, segment.ClaimId, StringComparison.OrdinalIgnoreCase));
                    if (!alreadyInList)
                    {
                        var claimInfo = session.Case.CaseTruth.ClaimPool.First(c => string.Equals(c.ClaimId, segment.ClaimId, StringComparison.OrdinalIgnoreCase));
                        aiResponse.RevealedClaims.Add(new RevealedClaim
                        {
                            ClaimId = claimInfo.ClaimId,
                            Stance = claimInfo.Type == ClaimType.Lie ? ClaimStance.ToldLie : ClaimStance.AdmittedTruth
                        });
                    }
                }
            }
        }

        private bool IsValidIntentionShift(string shift)
        {
            string lower = shift.ToLowerInvariant();
            if (lower == "none" || lower == "null" || lower == "brak" || lower == "brak_zmiany" || lower == "brak zmian" || lower == "no_change" || lower == "unchanged" || lower == "-")
            {
                return false;
            }
            return true;
        }

        private List<string> UnlockEligibleFacts(InterrogationSession session, SuspectResponse aiResponse, EvidenceItem? evidenceOnDesk)
        {
            var newlyUnlocked = new List<string>();

            // Trollowanie lub pytania spoza epoki nie moga odblokowac sekretow
            if (aiResponse.SemanticAnalysis.OutOfCharacterAttempt == true || aiResponse.SemanticAnalysis.PlayerApproach == PlayerApproach.OutOfEraOrInjection)
            {
                return newlyUnlocked;
            }

            // Zapisujemy stan sprzed tej tury, zeby w 1 turze nie odblokowaly sie dwie warstwy naraz
            var unlockedBeforeTurn = session.UnlockedFactIds.ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var fact in session.Case.ActorContext.LockedFacts)
            {
                if (session.UnlockedFactIds.Contains(fact.FactId) == true) continue;

                if (IsFactUnlocked(fact, session, unlockedBeforeTurn, aiResponse, evidenceOnDesk) == true)
                {
                    session.UnlockedFactIds.Add(fact.FactId);
                    newlyUnlocked.Add(fact.FactId);
                }
            }
            return newlyUnlocked;
        }

        private bool IsFactUnlocked(LockedFact fact, InterrogationSession session, HashSet<string> unlockedBeforeTurn, SuspectResponse aiResponse, EvidenceItem? evidenceOnDesk)
        {
            var cond = fact.UnlockCondition;

            foreach (var requiredFactId in cond.PrerequisiteFactIds)
            {
                if (!unlockedBeforeTurn.Contains(requiredFactId))
                {
                    return false;
                }
            }

            var checks = new List<bool>();

            if (cond.MinStress.HasValue)
            {
                checks.Add(session.Metrics.Stress >= cond.MinStress.Value);
            }
            if (cond.MinTrust.HasValue)
            {
                checks.Add(session.Metrics.Trust >= cond.MinTrust.Value);
            }
            if (cond.MaxPatience.HasValue)
            {
                checks.Add(session.Metrics.Patience <= cond.MaxPatience.Value);
            }
            if (cond.RequiredTopics.Count > 0)
            {
                checks.Add(cond.RequiredTopics.Any(t => session.DiscussedTopics.Contains(t)));
            }
            if (!string.IsNullOrWhiteSpace(cond.RequiredEvidenceId))
            {
                checks.Add(string.Equals(evidenceOnDesk?.ItemId, cond.RequiredEvidenceId, StringComparison.OrdinalIgnoreCase));
            }
            if (cond.AcceptedTriggers.Count > 0)
            {
                string trigger = aiResponse.SemanticAnalysis.BreakthroughTrigger?.Trim() ?? "";
                bool hasTrigger = !string.IsNullOrWhiteSpace(trigger) && !string.Equals(trigger, "none", StringComparison.OrdinalIgnoreCase);
                bool triggerMatched = hasTrigger && cond.AcceptedTriggers.Any(t => string.Equals(t, trigger, StringComparison.OrdinalIgnoreCase));
                checks.Add(triggerMatched);
            }

            if (checks.Count == 0) return false;
            if (cond.UnlockMode == UnlockMode.Any) return checks.Any(ok => ok);
            else return checks.All(ok => ok);
        }

        private void EvaluateTerminalState(InterrogationSession session, SuspectResponse aiResponse)
        {
            int revealedRequiredCount = session.Case.CaseTruth.RequiredClaimIds.Count(id => session.RevealedClaimIds.Contains(id));

            var bd = session.Case.CaseTruth.BreakdownCondition;

            bool enoughClaims = revealedRequiredCount >= bd.MinRevealedRequiredClaims;
            bool stressReached = bd.MinStress.HasValue && session.Metrics.Stress >= bd.MinStress.Value;
            bool trustReached = bd.MinTrust.HasValue && session.Metrics.Trust >= bd.MinTrust.Value;
            bool aiReady = aiResponse.SemanticAnalysis.ConfessionReady;

            if (enoughClaims && (stressReached || trustReached || aiReady) == true)
            {
                session.TerminalState = TerminalState.Breakdown;
                session.IsClosed = true;
                return;
            }

            if (session.Metrics.Patience <= 0)
            {
                if (session.Metrics.Stress >= 90) session.TerminalState = TerminalState.Fainted;
                else if (session.Metrics.Stress >= 70) session.TerminalState = TerminalState.Panic;
                else if (session.Metrics.Trust <= 20) session.TerminalState = TerminalState.ShutDown;
                else if (session.Metrics.Stress > 50) session.TerminalState = TerminalState.Panic;
                else session.TerminalState = TerminalState.ShutDown;

                session.IsClosed = true;
            }
        }

        private void FixVisualCue(InterrogationSession session, SuspectResponse aiResponse)
        {
            if (session.TerminalState == TerminalState.Breakdown)
            {
                aiResponse.VisualCue = VisualCue.Broken;
                return;
            }
            if (session.TerminalState == TerminalState.Fainted)
            {
                aiResponse.VisualCue = VisualCue.Fainting;
                return;
            }
            if (session.TerminalState == TerminalState.Panic && aiResponse.VisualCue == VisualCue.Calm)
            {
                aiResponse.VisualCue = VisualCue.Sweating;
                return;
            }
            if (session.TerminalState == TerminalState.ShutDown && aiResponse.VisualCue == VisualCue.Calm)
            {
                aiResponse.VisualCue = VisualCue.Defensive;
                return;
            }

            if (session.Metrics.Stress >= 85 && aiResponse.VisualCue == VisualCue.Calm)
            {
                aiResponse.VisualCue = VisualCue.Sweating;
            }
        }

        public VerdictResponse EvaluateVerdict(InterrogationSession session, VerdictRequest request)
        {
            var markedSet = request.MarkedClaimIds.ToHashSet(StringComparer.OrdinalIgnoreCase);

            var matchedRequired = session.Case.CaseTruth.RequiredClaimIds.Where(id => markedSet.Contains(id)).ToList();
            var missedRequired = session.Case.CaseTruth.RequiredClaimIds.Where(id => !markedSet.Contains(id)).ToList();

            var lies = session.Case.CaseTruth.ClaimPool.Where(c => c.Type == ClaimType.Lie).Select(c => c.ClaimId).ToList();
            var caughtLies = lies.Where(id => markedSet.Contains(id)).ToList();
            var missedLies = lies.Where(id => !markedSet.Contains(id)).ToList();

            bool evidenceComplete = missedRequired.Count == 0;

            if (!session.Case.CaseTruth.VerdictOutcomes.TryGetValue(request.SelectedVerdict, out var rule)) { throw new InvalidOperationException($"Brak reguły werdyktu dla {request.SelectedVerdict}"); }

            var response = new VerdictResponse
            {
                SessionId = session.SessionId,
                SelectedVerdict = request.SelectedVerdict,
                MatchesCaseTruth = rule.MatchesTruth,
                MatchesPartyOrder = rule.MatchesPartyOrder,
                EvidenceComplete = evidenceComplete,
                PartyDelta = rule.PartyDelta,
                UndergroundDelta = rule.UndergroundDelta,
                SanityDelta = rule.SanityDelta,
                BreakdownAchieved = session.TerminalState == TerminalState.Breakdown,
                FinalTerminalState = session.TerminalState,
                MatchedRequiredClaims = matchedRequired,
                MissedRequiredClaims = missedRequired,
                CaughtLies = caughtLies,
                MissedLies = missedLies,
                EvaluationSummary = evidenceComplete ? rule.FullEvidenceSummary : rule.IncompleteEvidenceSummary
            };

            session.IsClosed = true;
            session.VerdictResult = response;
            return response;
        }
    }
}
