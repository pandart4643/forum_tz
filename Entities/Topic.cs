namespace ForumApi.Entities
{
    public class Topic
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null;
        public string Description { get; set; } = null;

        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
