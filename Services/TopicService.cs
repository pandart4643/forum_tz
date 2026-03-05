using ForumApi.Data;
using ForumApi.DTO;
using ForumApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForumApi.Services;

public class TopicService
{
    private readonly ForumDbContext _db;
    public TopicService(ForumDbContext db) => _db = db;

    public async Task<Topic> Create(Guid userId, CreateTopicRequest req)
    {
        var title = (req.Title ?? "").Trim();
        var desc = (req.Description ?? "").Trim();

        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("Title пустой");
        if (string.IsNullOrWhiteSpace(desc)) throw new InvalidOperationException("Description пустой");

        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = desc,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Topics.Add(topic);
        await _db.SaveChangesAsync();
        return topic;
    }

    public async Task<PagedResult<TopicListItemDto>> GetPaged(int page, int pageSize)
    {
        page = page <= 0 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

        var query = _db.Topics.AsNoTracking().OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new TopicListItemDto(t.Id, t.Title, t.Description, t.CreatedBy, t.CreatedAt))
            .ToListAsync();

        return new PagedResult<TopicListItemDto>(items, page, pageSize, total);
    }

    public async Task<Topic> GetById(Guid id)
    {
        return await _db.Topics.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
               ?? throw new KeyNotFoundException("Тема не найдена");
    }
}