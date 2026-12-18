using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OP_API.Models;
using OP_API.Services;
using Microsoft.AspNetCore.Http;

namespace OP_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InterrogationController : ControllerBase
{
    private readonly IDialogueService _dialogueService;
    private readonly ILogger<InterrogationController> _logger;

    public InterrogationController(IDialogueService dialogueService, ILogger<InterrogationController> logger)
    {
        _dialogueService = dialogueService;
        _logger = logger;
    }

    [EndpointSummary("Lista dostępnych spraw")]
    [EndpointDescription("Zwraca wszystkie wczytane teczki z folderu Data/Cases (case_id, numer i tytuł), żeby można było wybrać konkretnego zatrzymanego przed startem.\n200 = lista gotowa")]
    [ProducesResponseType(typeof(IReadOnlyList<CaseSummaryDto>), StatusCodes.Status200OK)]
    [HttpGet("cases")]
    public ActionResult<IReadOnlyList<CaseSummaryDto>> GetCases()
    {
        return Ok(_dialogueService.GetAvailableCases());
    }

    [EndpointSummary("Start przesłuchania (losuje albo ładuje sprawę)")]
    [EndpointDescription("Odpala nową sesję i oddaje session_id, jawną teczkę zatrzymanego (bez tajnych faktów i prawdy sprawy) oraz startowe statystyki. Bez parametru caseId backend sam losuje sprawę z puli.\n200 = sesja gotowa, 404 = nie ma sprawy o takim caseId")]
    [ProducesResponseType(typeof(InitialContextResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("initial-context")]
    public ActionResult<InitialContextResponse> GetInitialContext([FromQuery] string? caseId = null)
    {
        try
        {
            return Ok(_dialogueService.CreateInitialContext(caseId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [EndpointSummary("Główny zapalnik Wyślij/Enter")]
    [EndpointDescription("Tutaj wysyłamy 3 rzeczy: 1. ID sesji (session_id), 2. Prompt gracza (player_input) oraz opcjonalnie ID przedmiotu dowodowego na stole (evidence_item_id)." +
        "\nBackend robi tutaj całą czarną magię i matematykę: wysyła zapytanie do AI, przelicza cierpliwość/zaufanie/stres oraz sprawdza kłódki na tajnych faktach i stany końcowe. W odpowiedzi InterrogationTurnResponse daje gotową wypowiedź podejrzanego do wrzucenia na ekran." +
        "\n200 = wszystko ok, 404 = brak sesji, 409 = przesłuchanie już zamknięte (czas na werdykt), 502 = błąd serwera LLM (informacja do Kuby Płocicy)")]
    [ProducesResponseType(typeof(InterrogationTurnResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [HttpPost("turn")]
    public async Task<ActionResult<InterrogationTurnResponse>> ProcessTurn([FromBody] InterrogationTurnRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _dialogueService.ProcessTurnAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("LLM")) return StatusCode(502, new { error = ex.Message });
            else return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [EndpointSummary("Zamknięcie sprawy i ocena werdyktu")]
    [EndpointDescription("Gracz wybiera jedną z 4 pieczęci z GDD (selected_verdict) i wysyła wyklikane z rozmowy tropy (marked_claim_ids). Backend sprawdza to z prawdą sprawy i oddaje kompletność dowodów oraz delty dla partii, podziemia i sanity.\n200 = sprawa rozliczona, 404 = brak sesji, 400 = brak reguły werdyktu w pliku sprawy")]
    [ProducesResponseType(typeof(VerdictResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost("verdict")]
    public ActionResult<VerdictResponse> SubmitVerdict([FromBody] VerdictRequest request)
    {
        try
        {
            return Ok(_dialogueService.SubmitVerdict(request));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [EndpointSummary("Pełny zrzut sesji do debugu (JSON)")]
    [EndpointDescription("Oddaje całą historię rozmowy razem z promptami systemowymi, JSON Schema, surowymi odpowiedziami AI i zmianami statystyk po każdej turze (pod przycisk pobrania szczegółowego logu).\n200 = zrzut gotowy, 404 = brak sesji")]
    [ProducesResponseType(typeof(SessionExportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("sessions/{sessionId}/export")]
    public ActionResult<SessionExportDto> ExportSession(string sessionId)
    {
        try
        {
            return Ok(_dialogueService.GetSessionExport(sessionId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
