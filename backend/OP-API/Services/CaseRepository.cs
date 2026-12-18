using System.Text.Json;
using System.Text.Json.Serialization;
using OP_API.Models;

namespace OP_API.Services
{
    public interface ICaseRepository
    {
        IReadOnlyList<CaseSummaryDto> GetAllSummaries();
        CaseDefinition? GetById(string caseId);
        CaseDefinition GetRandomCase();
    }

    public class CaseRepository : ICaseRepository
    {
        private Dictionary<string, CaseDefinition> _cases = new(StringComparer.OrdinalIgnoreCase);

        public CaseRepository(IHostEnvironment env)
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());

            var casesDir = Path.Combine(env.ContentRootPath, "Data", "Cases");
            if(!Directory.Exists(casesDir)) { throw new InvalidOperationException("Nie ma katalogu Cases z JSONami spraw"); }

            var files = Directory.GetFiles(casesDir, "*.json", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                var json = File.ReadAllText(file);
                var caseDef = JsonSerializer.Deserialize<CaseDefinition>(json, options);
                if(caseDef == null || string.IsNullOrWhiteSpace(caseDef.PublicDossier.CaseId)) { throw new InvalidOperationException($"Plik {file} jest uszkodzony"); }

                if (!_cases.TryAdd(caseDef.PublicDossier.CaseId, caseDef)) { throw new InvalidOperationException("Podane ID już istnieje"); }
            }

            if(_cases.Count == 0) { throw new InvalidOperationException("W podanym folderze nie ma żadnych spraw"); }
        }

        public IReadOnlyList<CaseSummaryDto> GetAllSummaries()
        {
            return _cases.Values.OrderBy(c => c.PublicDossier.CaseId).Select(c => new CaseSummaryDto { CaseId = c.PublicDossier.CaseId, CaseNumber = c.PublicDossier.CaseNumber, CaseTitle = c.PublicDossier.CaseTitle }).ToList();
        }

        public CaseDefinition? GetById(string caseId)
        {
            return _cases.TryGetValue(caseId, out var c) ? c : null;
        }

        public CaseDefinition GetRandomCase()
        {
            var list = _cases.Values.ToList();
            return list[Random.Shared.Next(list.Count)];
        }
    }
}
