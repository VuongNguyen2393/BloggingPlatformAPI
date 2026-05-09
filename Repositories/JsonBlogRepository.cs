using System.Text.Json;
using BloggingPlatformApi.Models;

namespace BloggingPlatformApi.Repositories
{
  public class JsonBlogRepository : IBlogRepository
  {
    private readonly string _jsonFile = "./Data/Blogs.json";
    public JsonBlogRepository()
    {
      if (!File.Exists(_jsonFile))
      {
        var initContent = JsonSerializer.Serialize("[]", new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_jsonFile, initContent);
      }
    }
    public async Task Creat(Blog blog)
    {
      var blogs = await SelectAll() ?? new List<Blog>();
      blogs.Add(blog);
      await Save(blogs);
    }

    public Task Delete(int id)
    {
      throw new NotImplementedException();
    }

    public Task<List<Blog>> SelectAll()
    {
      var blogStrs = File.ReadAllText(_jsonFile);
      return Task.FromResult(JsonSerializer.Deserialize<List<Blog>>(blogStrs) ?? new List<Blog>());
    }

    public async Task<Blog> SelectById(int id)
    {
      var blogs = await SelectAll();
      var targetBlog = blogs.FirstOrDefault(b => b.Id == id);
      return targetBlog;
    }

    public async Task Save(List<Blog> blogs)
    {
      var blogStrs = JsonSerializer.Serialize(blogs, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(_jsonFile, blogStrs);
    }
  }
}