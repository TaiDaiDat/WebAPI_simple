using Microsoft.AspNetCore.Mvc;
using WebAPI_simple.Repositories;
using WebAPI_simple.Models.DTO;

namespace WebAPI_simple.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherRepository _publisherRepository;

        public PublishersController(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        [HttpGet]
        public IActionResult GetAllPublishers()
        {
            var publishers = _publisherRepository.GetAllPublishers();
            return Ok(publishers);
        }

        [HttpGet("{id}")]
        public IActionResult GetPublisherById(int id)
        {
            var publisher = _publisherRepository.GetPublisherById(id);
            if (publisher == null) return NotFound();
            return Ok(publisher);
        }

        [HttpPost]
        public IActionResult AddPublisher(AddPublisherRequestDTO dto)
        {
            var added = _publisherRepository.AddPublisher(dto);
            return Ok(added);
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePublisherById(int id, PublisherNoIdDTO dto)  
        {
            var updated = _publisherRepository.UpdatePublisherById(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePublisherById(int id)
        {
            var deleted = _publisherRepository.DeletePublisherById(id);
            if (deleted == null) return NotFound();
            return Ok(deleted);
        }
    }
}
