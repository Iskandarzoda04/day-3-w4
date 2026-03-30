
namespace Task;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }

    private static List<Post> _posts = new List<Post>();

    public static void CreatPost(Post post)
    {
        if (post == null)
        {
            return;
        }

        _posts.Add(post);
    }

    public static List<Post> GetPosts()
    {
        return _posts;
    }

    public static Post? GetPostById(int id)
    {
        foreach (var item in _posts)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    public static Post? GetPostByName( string name)
    {
        foreach (var item in _posts)
        {
            if (item.Title == name)
            {
                return item;
            }
        }
        return null;
    }

    public static List<Post> GetPostByDate(DateTime dateTime)
    {
        List<Post> newDatetime = new List<Post>();
        foreach (var item in _posts)
        {
            if (item.CreatedAt == dateTime.Date)
            {
                newDatetime.Add(item);
            }
        }
        return newDatetime;
    }

    public static  List<Post> GetPostByCategory( int id)
    {
        List<Post> newIdList = new List<Post>();
        foreach (var item in _posts)
        {
            if (item.CategoryId == id)
            {
                newIdList.Add(item);
            }
        }
        return newIdList;
    }

    public static void DeletePost(int id)
    {
        if (_posts == null)
        {
            Console.WriteLine("Spisoli posto kholiya!");
            return;
        }
        foreach (var item in _posts)
        {
            if (item.Id == id)
            {
                _posts.Remove(item);
                return;
            }
        }
    }
}
