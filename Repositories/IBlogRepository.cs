using BloggingPlatformApi.Models;

namespace BloggingPlatformApi.Repositories
{
  public interface IBlogRepository
  {
    Task<Blog> SelectById(int id);
    Task<List<Blog>> SelectAll();
    Task Creat(Blog blog);
    Task<Blog> Update(int id, Blog blog);
    Task Delete(int id);

  }
}