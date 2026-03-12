using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnswersController : ControllerBase
{
    private readonly IAnswerService _answerService;
    private readonly ILogger<AnswersController> _logger;

    public AnswersController(IAnswerService answerService, ILogger<AnswersController> logger)
    {
        _answerService = answerService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAnswer(int id)
    {
        var answer = await _answerService.GetAnswerByIdAsync(id);

        if (answer == null)
        {
            return NotFound(new { message = "Answer not found" });
        }

        return Ok(new
        {
            id = answer.Id,
            body = answer.Body,
            voteCount = answer.VoteCount,
            isAccepted = answer.IsAccepted,
            createdAt = answer.CreatedAt,
            updatedAt = answer.UpdatedAt,
            questionId = answer.QuestionId,
            userId = answer.UserId,
            userName = answer.User.Username
        });
    }

    [HttpGet("question/{questionId}")]
    public async Task<IActionResult> GetAnswersByQuestion(int questionId)
    {
        var answers = await _answerService.GetAnswersByQuestionIdAsync(questionId);

        return Ok(answers.Select(a => new
        {
            id = a.Id,
            body = a.Body,
            voteCount = a.VoteCount,
            isAccepted = a.IsAccepted,
            createdAt = a.CreatedAt,
            updatedAt = a.UpdatedAt,
            questionId = a.QuestionId,
            userId = a.UserId,
            userName = a.User.Username
        }));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateAnswer([FromBody] AnswerCreateDto dto)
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
        var result = await _answerService.CreateAnswerAsync(dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message, answerId = result.Answer!.Id });
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateAnswer(int id, [FromBody] AnswerUpdateDto dto)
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
        var result = await _answerService.UpdateAnswerAsync(id, dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteAnswer(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var result = await _answerService.DeleteAnswerAsync(id, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpPost("{id}/accept")]
    [Authorize]
    public async Task<IActionResult> AcceptAnswer(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var result = await _answerService.AcceptAnswerAsync(id, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }
}
