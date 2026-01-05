using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books.Features.Publishers.Dtos;

namespace my_books.Features.Publishers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private PublishersService _publishersService;

        public PublishersController(PublishersService publishersService)
        {
            _publishersService = publishersService;
        }

        [HttpPost]
        public IActionResult CreatePublisher([FromBody] CreatePublisherDto createPublisherDto)
        {
            if (!ModelState.IsValid || createPublisherDto == null)
            {
                return BadRequest();
            }

            _publishersService.AddPublisher(createPublisherDto);
            return Ok();
        }
    }
}
