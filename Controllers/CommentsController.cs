using ForumApi.DTO;
using ForumApi.Entities;
using ForumApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForumApi.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly CommentService _comments;
    public CommentsController(CommentService comments) => _comments = comments;

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCommentRequest req)
    {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var roleStr = User.FindFirstValue(ClaimTypes.Role)!;
            var role = Enum.Parse<UserRole>(roleStr);

            var updated = await _comments.Update(userId, role, id, req);
            return Ok(updated);
        }
        
    

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var roleStr = User.FindFirstValue(ClaimTypes.Role)!;
            var role = Enum.Parse<UserRole>(roleStr);

            await _comments.Delete(userId, role, id);
            return NoContent();
        }
}