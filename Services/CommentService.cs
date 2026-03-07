using ForumApi.Data;
using ForumApi.DTO;
using ForumApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForumApi.Services;

public class CommentService
{
    private readonly ForumDbContext _db;
    public CommentService(ForumDbContext db) => _db = db;

    public async Task<Comment> Create(Guid userId, Guid topicId, CreateCommentRequest req)
    {
        var content = (req.Content ?? "").Trim();
        if (string.IsNullOrWhiteSpace(content))
            throw new InvalidOperationException("Комментарий пустой");

        // тема 
        var topicExists = await _db.Topics.AnyAsync(t => t.Id == topicId);
        if (!topicExists) throw new KeyNotFoundException("Тема не найдена");

        // если reply — parent должен существовать и быть в этой теме
        if (req.ParentCommentId != null)
        {
            var parentOk = await _db.Comments.AnyAsync(c =>
                c.Id == req.ParentCommentId && c.TopicId == topicId);

            if (!parentOk) throw new InvalidOperationException("ParentCommentId некорректен");
        }

        var cmt = new Comment
        {
            Id = Guid.NewGuid(),
            TopicId = topicId,
            ParentCommentId = req.ParentCommentId,
            Content = content,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _db.Comments.Add(cmt);
        await _db.SaveChangesAsync();
        return cmt;
    }

    public async Task<Comment> Update(Guid currentUserId, UserRole currentRole, Guid commentId, UpdateCommentRequest req)
    {
        var content = (req.Content ?? "").Trim();
        if (string.IsNullOrWhiteSpace(content))
            throw new InvalidOperationException("Комментарий пустой");

        var cmt = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId)
                  ?? throw new KeyNotFoundException("Комментарий не найден");

        if (currentRole != UserRole.Admin && cmt.CreatedBy != currentUserId)
            throw new UnauthorizedAccessException("Нет прав редактировать чужой комментарий");

        cmt.Content = content;
        cmt.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return cmt;
    }

    public async Task Delete(Guid currentUserId, UserRole currentRole, Guid commentId)
    {
        var cmt = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId)
                  ?? throw new KeyNotFoundException("Комментарий не найден");

        if (currentRole != UserRole.Admin && cmt.CreatedBy != currentUserId)
            throw new UnauthorizedAccessException("Нет прав удалять чужой комментарий");

        _db.Comments.Remove(cmt);
        await _db.SaveChangesAsync();
    }

    public async Task<List<CommentTreeDto>> GetTree(Guid topicId)
    {
        var comments = await _db.Comments.AsNoTracking()
            .Where(c => c.TopicId == topicId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var userIds = comments.Select(c => c.CreatedBy).Distinct().ToList();

        var userNames = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Name);

        var rootKey = Guid.Empty;

        var lookup = comments
            .GroupBy(c => c.ParentCommentId ?? rootKey)
            .ToDictionary(g => g.Key, g => g.ToList());

        CommentTreeDto Map(Comment c)
        {
            var children = lookup.TryGetValue(c.Id, out var list) ? list : new List<Comment>();
            var childDtos = children.Select(Map).ToList();

            var authorName = userNames.TryGetValue(c.CreatedBy, out var n) ? n : "Unknown";

            return new CommentTreeDto(
                Id: c.Id,
                TopicId: c.TopicId,
                ParentCommentId: c.ParentCommentId,
                CreatedBy: c.CreatedBy,
                CreatedByName: authorName,
                Content: c.Content,
                CreatedAt: c.CreatedAt,
                UpdatedAt: c.UpdatedAt,
                IsEdited: c.UpdatedAt != null,
                DirectRepliesCount: children.Count,
                Children: childDtos
            );
        }

        var roots = lookup.TryGetValue(rootKey, out var rootList) ? rootList : new List<Comment>();
        return roots.Select(Map).ToList();
    }
}