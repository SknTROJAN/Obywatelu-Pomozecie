using System.Threading.Tasks;
using OP_API.Models;

namespace OP_API.Services;

public interface IDialogueService
{
    IReadOnlyList<CaseSummaryDto> GetAvailableCases();
    InitialContextResponse CreateInitialContext(string? caseId = null);
    Task<InterrogationTurnResponse> ProcessTurnAsync(InterrogationTurnRequest request, CancellationToken cancellationToken = default);
    VerdictResponse SubmitVerdict(VerdictRequest request);
    SessionExportDto GetSessionExport(string sessionId);
}
