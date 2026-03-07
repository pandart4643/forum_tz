using ForumApi.DTO;
using ForumApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForumApi.Controllers;

[ApiController]
[Route("api/topics")]
public class TopicsController : ControllerBase
{
    private readonly TopicService _topics;
    private readonly CommentService _comments;
    public TopicsController(TopicService topics, CommentService comments)
    {
        _topics = topics;
        _comments = comments;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var res = await _topics.GetPaged(page, pageSize);
        return Ok(res);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        {
            var topic = await _topics.GetById(id);
            return Ok(topic);
        }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTopicRequest req)
    {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var topic = await _topics.Create(userId, req);
            return Ok(topic);
    }

    [HttpGet("{topicId:guid}/comments")]
    public async Task<IActionResult> GetCommentsTree(Guid topicId)
    {
        var tree = await _comments.GetTree(topicId);
        return Ok(tree);
    }

    [Authorize]
    [HttpPost("{topicId:guid}/comments")]
    public async Task<IActionResult> AddComment(Guid topicId, [FromBody] CreateCommentRequest req)
    {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cmt = await _comments.Create(userId, topicId, req);
            return Ok(cmt);
        
    }
}
