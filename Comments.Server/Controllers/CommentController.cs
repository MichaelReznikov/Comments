using Comments.Server.Interfaces;
using Comments.Server.Models;
using Comments.Server.Services;
using Comments.Server.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Comments.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly RabbitMqPublisher _publisher;
        public CommentController(ICommentService commentService, RabbitMqPublisher publisher)
        {
            _commentService = commentService;
            _publisher = publisher;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var result = await _commentService.DeleteComment(commentId);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }

        [HttpGet("{commentId}")]
        public async Task<IActionResult> GetCommentById(Guid commentId)
        {
            var comment = await _commentService.GetCommentById(commentId);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] CommentViewModel comment)
        {
            await _publisher.PublishAsync(comment);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetComments([FromQuery] bool isAscending = true, [FromQuery] string sortFieldName = "CreatedDate")
        {
            var comments = await _commentService.GetComments(isAscending, sortFieldName);
            return Ok(comments);
        }
    }
}
