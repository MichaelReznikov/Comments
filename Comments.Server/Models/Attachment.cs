namespace Comments.Server.Models
{
    public class Attachment
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string FileName { get; set; }  
        public string? Url { get; set; }
        public byte[] FileContent { get; set; }
        public string ContentType { get; set; }
    }
}
