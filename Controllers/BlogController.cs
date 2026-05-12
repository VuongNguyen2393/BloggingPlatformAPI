using BloggingPlatformApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloggingPlatformApi.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class BlogController(IBlogService service) : ControllerBase
  {
    private readonly IBlogService _service = service;
    [HttpGet]
    public IActionResult GetAll()
    {
      var blogs = _service.GetAllBlog();
      return Ok(blogs);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
      var targetBlog = _service.GetBlogById(id);
      return Ok(targetBlog);
    }

    [HttpPost]
    public IActionResult CreateBlog([FromBody] Blog request)
    {
      _service.CreateBlog(request);
      return Created();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateBlog(int id, [FromBody] Blog request)
    {
      _service.UpdateBlog(id, request);
      return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBlog(int id)
    {
      _service.DeleteBlog(id);
      return NoContent();
    }
  }
}