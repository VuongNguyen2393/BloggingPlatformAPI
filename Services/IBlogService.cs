using BloggingPlatformApi.Models;

namespace BloggingPlatformApi
{
  public interface IBlogService
  {
    Task CreateBlog(Blog blog);
    Task<Blog> UpdateBlog(int id, Blog blog);
    Task DeleteBlog(int id);
    Task<Blog> GetBlogById(int id);
    Task<List<Blog>> GetAllBlog();
  }
}