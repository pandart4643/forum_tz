namespace ForumApi.DTO;

public record CreateTopicRequest(string Title, string Description);

public record TopicListItemDto(
    Guid Id,
    string Title,
    string Description,
    Guid CreatedBy,
    string CreatedByName,
    DateTime CreatedAt
);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);