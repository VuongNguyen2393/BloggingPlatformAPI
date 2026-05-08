using BloggingPlatformApi.Models;
using BloggingPlatformApi.Repositories;

namespace BloggingPlatformApi.Services
{
  public class BlogService(IBlogRepository blogRepository) : IBlogService
  {
    private readonly IBlogRepository _blogRepository = blogRepository;
    public async Task CreateBlog(Blog blog)
    {
      await _blogRepository.Creat(blog);
    }

    public async Task DeleteBlog(int id)
    {
      var targetBlog = await _blogRepository.SelectById(id) ?? throw new FileNotFoundException(); ;
      await _blogRepository.Delete(id);
    }

    public async Task<List<Blog>> GetAllBlog()
    {
      return await _blogRepository.SelectAll();
    }

    public async Task<Blog> GetBlogById(int id)
    {
      var blog = await _blogRepository.SelectById(id) ?? throw new FileNotFoundException();
      return await _blogRepository.SelectById(id);
    }

    public async Task<Blog> UpdateBlog(int id, Blog blog)
    {
      var orgBlog = await _blogRepository.SelectById(id) ?? throw new FileNotFoundException();
      await _blogRepository.Update(id, blog);
      return blog;
    }
  }
}