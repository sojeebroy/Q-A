using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoteController : ControllerBase
{
    private readonly IVoteService _voteService;
    private readonly ILogger<VoteController> _logger;

    public VoteController(IVoteService voteService, ILogger<VoteController> logger)
    {
        _voteService = voteService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Vote([FromBody] VoteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var result = await _voteService.VoteAsync(dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpGet("question/{questionId}")]
    public async Task<IActionResult> GetQuestionVotes(int questionId)
    {
        var voteCount = await _voteService.GetVoteCountAsync(questionId, null);
        return Ok(new { questionId, voteCount });
    }

    [HttpGet("answer/{answerId}")]
    public async Task<IActionResult> GetAnswerVotes(int answerId)
    {
        var voteCount = await _voteService.GetVoteCountAsync(null, answerId);
        return Ok(new { answerId, voteCount });
    }

    [HttpGet("check")]
    [Authorize]
    public async Task<IActionResult> CheckUserVote([FromQuery] int? questionId, [FromQuery] int? answerId)
    {
        if (questionId == null && answerId == null)
        {
            return BadRequest(new { message = "Either questionId or answerId must be provided" });
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var hasVoted = await _voteService.HasUserVotedAsync(userId, questionId, answerId);

        return Ok(new { hasVoted, questionId, answerId });
    }
}
