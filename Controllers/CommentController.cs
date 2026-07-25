using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Comment;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly ICommentRepository _commentRepository;

        private readonly IStockRepository _stockRepository;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(ApplicationDBContext context, ICommentRepository commentRepository, IStockRepository stockRepository, UserManager<AppUser> userManager)
        {
            _commentRepository = commentRepository;
            _context = context;
            _stockRepository = stockRepository;
            _userManager = userManager;
        }

        // GET: api/comment
        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetComments()
        {
            var comments = await _commentRepository.GetAllCommentsAsync();

            var commentsDto = comments
            .Select(comment => comment.ToCommentDto())
            .ToList();
            return Ok(commentsDto);
        }

        //Post: api/comment


        [HttpPost]
        public async Task<ActionResult<Comment>> CreateComment([FromBody] CreateCommentRequestDto commentDto)
        {
            // 🔥 Stock var mı kontrol et
            var stock = await _stockRepository.GetStockByIdAsync(commentDto.StockId);

            if (stock == null)
            {
                return BadRequest("Invalid StockId");
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }
            var commentModel = commentDto.ToCommentFromCreateDTO(userId);
            var createdComment = await _commentRepository.CreateCommentAsync(commentModel);

            return CreatedAtAction(nameof(GetCommentById), new { id = createdComment.Id }, createdComment.ToCommentDto());
        }

        // GET: api/comment/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CommentDto>> GetCommentById(int id)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(id);

            if (comment == null)
            {
                return NotFound();
            }

            return Ok(comment.ToCommentDto());
        }

        // DELETE: api/comment/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var deletedComment = await _commentRepository.DeleteAsync(id);

            if (deletedComment == null)
            {
                return NotFound();
            }
            return Ok(deletedComment.ToCommentDto());
        }

        // PUT: api/comment/{id}
        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateCommentRequestDto updateDto)
        {


            var commentModel = await _commentRepository.UpdateCommentAsync(updateDto);

            if (commentModel == null)
            {
                return NotFound();
            }




            return Ok(commentModel.ToCommentDto());
        }

    }
}