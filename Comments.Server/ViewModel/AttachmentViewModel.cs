namespace Comments.Server.ViewModel
{
    public class AttachmentViewModel
    { 
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string? Url { get; set; }
        public byte[] FileContent { get; set; }
        public string Type { get; set; }
    }
}
