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

    public async Task Delete(int id)
    {
      var blogs = await SelectAll();
      var targetBlog = blogs.FirstOrDefault(b => b.Id == id) ?? throw new KeyNotFoundException($"Blog with id {id} not found");
      blogs.Remove(targetBlog);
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
      if (targetBlog == null) throw new KeyNotFoundException($"Blog with id {id} not found");
      return targetBlog;
    }

    public async Task Save(List<Blog> blogs)
    {
      var blogStrs = JsonSerializer.Serialize(blogs, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(_jsonFile, blogStrs);
    }

    public async Task Update(int id, Blog blog)
    {
      var blogs = await SelectAll();
      var targetBlog = blogs.First(b => b.Id == id) ?? throw new FileNotFoundException();
      targetBlog.Title = blog.Title;
      targetBlog.Content = blog.Content;
      targetBlog.Category = blog.Category;
      targetBlog.Tags = blog.Tags;
      targetBlog.UpdatedAt = DateTime.UtcNow;
      await Save(blogs);
    }
  }
}