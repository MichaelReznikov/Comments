using Comments.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comments.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FileController : Controller
    {
        private readonly FileService _fileService;

        public FileController(FileService fileService)
        {
            _fileService = fileService;
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetImage(Guid id)
        {
            var file = await _fileService.GetFileById(id);

            if (file == null)
                return NotFound();

            return File(file.FileContent, file.ContentType);
        }
    }
}
