namespace ForumApi.DTO;

public record CreateCommentRequest(string Content, Guid? ParentCommentId);
public record UpdateCommentRequest(string Content);

public record CommentTreeDto(
    Guid Id,
    Guid TopicId,
    Guid? ParentCommentId,
    Guid CreatedBy,
    string Content,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsEdited,
    int DirectRepliesCount,
    List<CommentTreeDto> Children
);