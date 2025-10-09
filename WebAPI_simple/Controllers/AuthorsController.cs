using Microsoft.AspNetCore.Mvc;
using WebAPI_simple.Models.DTO;
using WebAPI_simple.Repositories;

namespace WebAPI_simple.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorsController(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        // GET: api/authors/get-all
        [HttpGet("get-all")]
        public IActionResult GetAll(
            [FromQuery] string? filterOn,
            [FromQuery] string? filterQuery)
        {
            var authors = _authorRepository.GetAllAuthors(filterOn, filterQuery);
            return Ok(authors);
        }

        // GET: api/authors/get-by-id/5
        [HttpGet("get-by-id/{id}")]
        public IActionResult GetById(int id)
        {
            var author = _authorRepository.GetAuthorById(id);
            if (author == null)
                return NotFound($"Author with ID {id} not found.");

            return Ok(author);
        }

        // POST: api/authors/add
        [HttpPost("add")]
        public IActionResult AddAuthor([FromBody] AddAuthorRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var added = _authorRepository.AddAuthor(dto);
            return Ok(added);
        }

        // PUT: api/authors/update/5
        [HttpPut("update/{id}")]
        public IActionResult UpdateAuthor(int id, [FromBody] AddAuthorRequestDTO dto)
        {
            // Map AddAuthorRequestDTO to AuthorNoIdDTO
            var authorNoIdDTO = new AuthorNoIdDTO
            {
                FullName = dto.FullName
            };

            var updated = _authorRepository.UpdateAuthorById(id, authorNoIdDTO);
            if (updated == null)
                return NotFound($"Author with ID {id} not found.");

            return Ok(updated);
        }

        // DELETE: api/authors/delete/5
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteAuthor(int id)
        {
            try
            {
                var deleted = _authorRepository.DeleteAuthorById(id);
                if (deleted == null)
                    return NotFound($"Author with ID {id} not found.");

                return Ok(deleted);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
