using System.Security.Cryptography.X509Certificates;

public interface IRepository<T>
{
    public void Add(T item);
    public List<T> GetAll();
    public T Find(Func<T, bool> predicate);
    public void Delete(int id);
}

public class GenericRepository<T> : IRepository<T>
{
    public List<T> posts = new List<T>();
    public void Add(T item)
    {
        posts.Add(item);
    }

    public void Delete(int id)
    {
        posts.RemoveAt(id);
    }

    public T Find(Func<T, bool> predicate)
    {
        return posts.FirstOrDefault(predicate);
    }

    public List<T> GetAll()
    {
        return posts;
    }

}


public class Post
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
}

public class PostRepository
{
    GenericRepository<Post> genericRepository = new GenericRepository<Post>();
    public void CreatePost(string title, string description, int categoryId)
    {
        Post post = new Post();
        post.Title = title;
        post.Description = description;
        post.CategoryId = categoryId;

        genericRepository.Add(post);
    }

    public void GetPosts()
    {
        List<Post> posts = genericRepository.GetAll();
        foreach (var post in posts)
        {
            System.Console.WriteLine(post.Description);
        }
    }

    public void GetPostById(int id)
    {
        genericRepository.Find(p => p.Id == id);

    }
    public void GetPostByName(string name)
    {
        genericRepository.Find(p => p.Title == name);
    }
    public void GetPostByDate(DateTime date)
    {
        genericRepository.Find(p => p.CreatedAt == date);
    }
    public void GetPostByCategoryId(int categoryId)
    {
        genericRepository.Find(p => p.CategoryId == categoryId);
    }

    public void DeletePost(int id)
    {
        genericRepository.Delete(id);
    }

}
