using Comments.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Comments.Server.Services
{
    public class FileService
    {
        private readonly AppDbContext _appDbContext;
        public FileService(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<Attachment> GetFileById(Guid id)
        {
            return await _appDbContext.Attachments.FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
