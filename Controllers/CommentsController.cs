using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(ICommentService commentService, ILogger<CommentsController> logger)
    {
        _commentService = commentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateComment([FromBody] CommentCreateDto dto)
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
        var result = await _commentService.CreateCommentAsync(dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message, commentId = result.Comment!.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentUpdateDto dto)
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
        var result = await _commentService.UpdateCommentAsync(id, dto, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized();
        }

        var userId = int.Parse(userIdClaim);
        var result = await _commentService.DeleteCommentAsync(id, userId);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetComment(int id)
    {
        var comment = await _commentService.GetCommentByIdAsync(id);

        if (comment == null)
        {
            return NotFound(new { message = "Comment not found" });
        }

        return Ok(new
        {
            id = comment.Id,
            body = comment.Body,
            createdAt = comment.CreatedAt,
            updatedAt = comment.UpdatedAt,
            userId = comment.UserId,
            userName = comment.User.Username,
            questionId = comment.QuestionId,
            answerId = comment.AnswerId
        });
    }

    [HttpGet("question/{questionId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCommentsByQuestion(int questionId)
    {
        var comments = await _commentService.GetCommentsByQuestionIdAsync(questionId);

        return Ok(comments.Select(c => new
        {
            id = c.Id,
            body = c.Body,
            createdAt = c.CreatedAt,
            updatedAt = c.UpdatedAt,
            userId = c.UserId,
            userName = c.User.Username,
            questionId = c.QuestionId,
            answerId = c.AnswerId
        }));
    }

    [HttpGet("answer/{answerId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCommentsByAnswer(int answerId)
    {
        var comments = await _commentService.GetCommentsByAnswerIdAsync(answerId);

        return Ok(comments.Select(c => new
        {
            id = c.Id,
            body = c.Body,
            createdAt = c.CreatedAt,
            updatedAt = c.UpdatedAt,
            userId = c.UserId,
            userName = c.User.Username,
            questionId = c.QuestionId,
            answerId = c.AnswerId
        }));
    }
}
