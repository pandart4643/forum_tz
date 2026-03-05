namespace ForumApi.Entities
{
    public class Comment
    {
        public Guid Id { get; set; }

        public Guid TopicId { get; set; }
        public Guid? ParentCommentId { get; set; }

        public string Content { get; set; } = null!;

        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
