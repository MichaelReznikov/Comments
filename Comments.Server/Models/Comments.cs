namespace Comments.Server.Models
{
    public class Comment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string CommentText { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? ParentId { get; set; }
    }
}
