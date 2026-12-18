using System.Collections.Concurrent;
using OP_API.Models;

namespace OP_API.Services
{
    public interface ISessionStore
    {
        InterrogationSession CreateSession(CaseDefinition caseDef);
        bool TryGetSession(string sessionId, out InterrogationSession? session);
    }

    public class InMemorySessionStore : ISessionStore
    {
        private readonly ConcurrentDictionary<string, InterrogationSession> _sessions = new();

        public InterrogationSession CreateSession(CaseDefinition caseDef)
        {
            var guid = Guid.NewGuid().ToString("N");

            var session = new InterrogationSession();

            // CaseRepository wczytuje jeden plik z dysku, więc musimy robić kopię danych aby ich nie nadpisać
            var metrics = new InterrogationMetrics
            {
                Patience = caseDef.PublicDossier.InitialMetrics.Patience,
                Stress = caseDef.PublicDossier.InitialMetrics.Stress,
                Trust = caseDef.PublicDossier.InitialMetrics.Trust,
            };

            session.SessionId = guid;

            session.Case = caseDef;

            session.Metrics = metrics;

            session.TerminalState = TerminalState.None;

            session.ActiveIntention = caseDef.ActorContext.InitialIntention;

            foreach (var fact in caseDef.ActorContext.PublicFacts)
            {
                session.UnlockedFactIds.Add(fact.FactId);
            }

            _sessions.TryAdd(guid, session);

            return session;
        }

        public bool TryGetSession(string sessionId, out InterrogationSession? session)
        {
            return _sessions.TryGetValue(sessionId, out session);
        }
    }
}
