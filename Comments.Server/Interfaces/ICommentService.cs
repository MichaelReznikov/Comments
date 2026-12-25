using Comments.Server.Models;
using Comments.Server.ViewModel;

namespace Comments.Server.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentViewModel>> GetComments(bool isAscending = true, string sortFieldName = "CreatedDate");
        Task<bool> AddComment(CommentViewModel comment);
        Task<Comment> GetCommentById(Guid commentId);
        Task<bool> DeleteComment(Guid commentId);
    }
}
