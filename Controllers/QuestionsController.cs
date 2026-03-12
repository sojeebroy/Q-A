using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questionService;
    private readonly ILogger<QuestionsController> _logger;

    public QuestionsController(IQuestionService questionService, ILogger<QuestionsController> logger)
    {
        _questionService = questionService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetQuestions([FromQuery] string? search, [FromQuery] string? tag)
    {
        var questions = await _questionService.GetAllQuestionsAsync(search, tag);

        return Ok(questions.Select(q => new
        {
            id = q.Id,
            title = q.Title,
            body = q.Body,
            viewCount = q.ViewCount,
            voteCount = q.VoteCount,
            createdAt = q.CreatedAt,
            updatedAt = q.UpdatedAt,
            userId = q.UserId,
            userName = q.User.Username,
            answerCount = q.Answers.Count,
            tags = q.Tags.Select(t => new { id = t.Id, name = t.Name })
        }));
    }

    [HttpGet("latest")]
    public async Task<IActionResult> GetLatestQuestions([FromQuery] int count = 10)
    {
        var questions = await _questionService.GetLatestQuestionsAsync(count);

        return Ok(questions.Select(q => new
        {
            id = q.Id,
            title = q.Title,
            body = q.Body,
            viewCount = q.ViewCount,
            voteCount = q.VoteCount,
            createdAt = q.CreatedAt,
            updatedAt = q.UpdatedAt,
            userId = q.UserId,
            userName = q.User.Username,
            answerCount = q.Answers.Count,
            tags = q.Tags.Select(t => new { id = t.Id, name = t.Name })
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetQuestion(int id)
    {
        await _questionService.IncrementViewCountAsync(id);
        var question = await _questionService.GetQuestionByIdAsync(id);

        if (question == null)
        {
            return NotFound(new { message = "Question not found" });
        }

        return Ok(new
        {
            id = question.Id,
            title = question.Title,
            body = question.Body,
            viewCount = question.ViewCount,
            voteCount = question.VoteCount,
            createdAt = question.CreatedAt,
            updatedAt = question.UpdatedAt,
            userId = question.UserId,
            userName = question.User.Username,
            tags = question.Tags.Select(t => new { id = t.Id, name = t.Name }),
            answers = question.Answers.Select(a => new
            {
                id = a.Id,
                body = a.Body,
                voteCount = a.VoteCount,
                isAccepted = a.IsAccepted,
                createdAt = a.CreatedAt,
                updatedAt = a.UpdatedAt,
                userId = a.UserId,
                userName = a.User.Username,
                commentCount = a.Comments.Count,
                comments = a.Comments.Select(c => new
                {
                    id = c.Id,
                    body = c.Body,
                    createdAt = c.CreatedAt,
                    updatedAt = c.UpdatedAt,
                    userId = c.UserId,
                    userName = c.User.Username
                })
            }),
            comments = question.Comments.Select(c => new
            {
                id = c.Id,
                body = c.Body,
                createdAt = c.CreatedAt,
                updatedAt = c.UpdatedAt,
                userId = c.UserId,
                userName = c.User.Username
            })
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateQuestion([FromBody] QuestionCreateDto dto)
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
        var result = await _questionService.CreateQuestionAsync(dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message, questionId = result.Question!.Id });
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateQuestion(int id, [FromBody] QuestionUpdateDto dto)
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
        var result = await _questionService.UpdateQuestionAsync(id, dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var result = await _questionService.DeleteQuestionAsync(id, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }
}
