using Comments.Server.Interfaces;
using Comments.Server.Models;
using Comments.Server.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Comments.Server.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _appDbContext;

        public CommentService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<CommentViewModel>> GetComments(bool isAscending = true, string sortFieldName = "CreatedDate")
        {
            var comments = await _appDbContext.Comments
                .Join(_appDbContext.Users, c => c.UserId, u => u.Id, (c, u) => new { Comment = c, User = u })
                .Select(x => new CommentViewModel
                {
                    Id = x.Comment.Id,
                    ParentId = x.Comment.ParentId,
                    UserName = x.User.Name,
                    Email = x.User.Email,
                    HomePage = x.User.HomePage,
                    CommentText = x.Comment.CommentText,
                    CreatedDate = x.Comment.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    Attachments = _appDbContext.Attachments
                    .Where(a => a.CommentId == x.Comment.Id)
                    .Select(a => new AttachmentViewModel
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        Url = a.Url,
                        FileContent = a.FileContent,
                        Type = a.ContentType
                    }).ToList()
                }).ToListAsync();

            if (isAscending)
            {
                comments = comments.OrderBy(x => x.GetType().GetProperty(sortFieldName)?.GetValue(x)).ToList();
            }
            else
            {
                comments = comments.OrderByDescending(x => x.GetType().GetProperty(sortFieldName)?.GetValue(x)).ToList();
            }
            return comments;
        }

        public async Task<bool> AddComment(CommentViewModel comment)
        {
            try
            {
                var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Email == comment.Email);

                if(user == null)
                {
                    user = new User
                    {
                        Email = comment.Email,
                        Name = comment.UserName,
                        HomePage = comment.HomePage
                    };
                    user = _appDbContext.Users.Add(user).Entity;
                    await _appDbContext.SaveChangesAsync();
                }

                var newComment = new Comment
                {
                    ParentId = comment.ParentId,
                    UserId = user.Id,
                    CommentText = comment.CommentText,
                    CreatedDate = DateTime.Parse(comment.CreatedDate),
                };
                newComment = _appDbContext.Comments.Add(newComment).Entity;
                _appDbContext.Attachments.AddRange(comment.Attachments.Select(a => new Attachment
                {
                    Id = a.Id,
                    CommentId = newComment.Id,
                    FileName = a.FileName,
                    FileContent = a.FileContent,
                    ContentType = a.Type
                }));

                await _appDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<Comment> GetCommentById(Guid commentId)
        {
            return await _appDbContext.Comments.FirstAsync(c => c.Id == commentId);
        }

        public async Task<bool> DeleteComment(Guid commentId)
        {
            try
            {
                var comment = await GetCommentById(commentId);
                if (comment != null)
                {
                    _appDbContext.Comments.Remove(comment);
                    await _appDbContext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
