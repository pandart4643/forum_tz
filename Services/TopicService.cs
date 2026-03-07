using ForumApi.Data;
using ForumApi.DTO;
using ForumApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForumApi.Services;

public class TopicService
{
    private readonly ForumDbContext _db;
    public TopicService(ForumDbContext db) => _db = db;

    public async Task<TopicListItemDto> Create(Guid userId, CreateTopicRequest req)
    {
        var title = (req.Title ?? "").Trim();
        var desc = (req.Description ?? "").Trim();

        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("Заголовок пустой");
        if (string.IsNullOrWhiteSpace(desc)) throw new InvalidOperationException("Описание пустое");

        var normalized = title.ToLowerInvariant();
        var exists = await _db.Topics.AsNoTracking().AnyAsync(t => t.Title.ToLower() == normalized);
        if (exists) throw new InvalidOperationException("Тема с таким названием уже существует");

        var topic = new Topic
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = desc,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };
        _db.Topics.Add(topic);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("Тема с таким названием уже существует");
        }
        var authorName = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.Name)
            .FirstAsync();
        return new TopicListItemDto(topic.Id, topic.Title, topic.Description, topic.CreatedBy, authorName, topic.CreatedAt);
    }

    public async Task<PagedResult<TopicListItemDto>> GetPaged(int page, int pageSize)
    {
        page = page <= 0 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

        var query =
            from t in _db.Topics.AsNoTracking()
            join u in _db.Users.AsNoTracking() on t.CreatedBy equals u.Id
            orderby t.CreatedAt descending
            select new TopicListItemDto(
                t.Id,
                t.Title,
                t.Description,
                t.CreatedBy,
                u.Name,
                t.CreatedAt
                );
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<TopicListItemDto>(items, page, pageSize, total);
    }

    public async Task<TopicListItemDto> GetById(Guid id)
    {
        var dto = await (
            from t in _db.Topics.AsNoTracking()
            join u in _db.Users.AsNoTracking() on t.CreatedBy equals u.Id
            where t.Id == id
            select new TopicListItemDto(
                t.Id,
                t.Title,
                t.Description,
                t.CreatedBy,
                u.Name,
                t.CreatedAt
            )
        ).FirstOrDefaultAsync();
        return dto ?? throw new KeyNotFoundException("Тема не найдена");
    }

}