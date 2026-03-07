namespace ForumApi.DTO;

public class CreateCommentRequest
{
    public string Content { get; set; } = "";
    public Guid? ParentCommentId { get; set; }
}

public class UpdateCommentRequest
{
    public string Content { get; set; } = "";
}

public record CommentTreeDto(
    Guid Id,
    Guid TopicId,
    Guid? ParentCommentId,
    Guid CreatedBy,
    string CreatedByName,
    string Content,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsEdited,
    int DirectRepliesCount,
    List<CommentTreeDto> Children
);