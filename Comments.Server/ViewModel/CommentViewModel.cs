using System.ComponentModel.DataAnnotations;

namespace Comments.Server.ViewModel
{
    public class CommentViewModel
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[\p{L}\p{N} _-]+$")]
        public string UserName { get; set; }
        public string? HomePage { get; set; }
        [Required]
        [StringLength(5000, MinimumLength = 3)]
        public string CommentText { get; set; }
        public string CreatedDate { get; set; }
        public IEnumerable<AttachmentViewModel> Attachments { get; set; }
    }
}
