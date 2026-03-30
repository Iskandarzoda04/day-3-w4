using Task;

Post post1 = new Post()
{
    Id = 1,
    Title = "Hello my bro",
    Description = "I'm a good student",
    CategoryId = 4,
    CreatedAt = DateTime.Now
};

Post post2 = new Post()
{
    Id = 2,
    Title = "Hello evrony",
    Description = "Good job",
    CategoryId = 3,
    CreatedAt = DateTime.Now,
};

Post.CreatPost(post1);
Post.CreatPost(post2);

Console.WriteLine();
Console.WriteLine("----------------------------------------------------");
Console.WriteLine();

foreach (var item in Post.GetPosts())
{
    Console.WriteLine($"{item.Id} {item.Title}");
}

List<Post> posts = Post.GetPosts();
Post post = Post.GetPostByName("Hello my bro");

Console.WriteLine();
Console.WriteLine("Look post by Name");
Console.WriteLine();

if(post == null)
{
    Console.WriteLine("Post not found");
}
else
{
    Console.WriteLine(post.Title);
}

List<Post> postCategory = Post.GetPostByCategory(2);
Post.DeletePost(1);

Console.WriteLine();
Console.WriteLine("After deleting post");
Console.WriteLine();

foreach (var r in Post.GetPosts())
{
    Console.WriteLine($"{r.Id} {r.Title}");
}


Console.WriteLine();
Console.WriteLine("-----0-0-0-0-0-0-0-0-0-0-0-");
Console.WriteLine();


Category cat1 = new Category()
{
    Id = 2,
    Name = "math",
    CretedAt = DateTime.Now
};
Category cat2 = new Category()
{
    Id = 3,
    Name = "Gorg",
    CretedAt = DateTime.Now
};
Category cat3 = new Category()
{
    Id = 3,
    Name = "Gorgina",
    CretedAt = DateTime.Now
};
Category cat4 = new Category()
{
    Id = 4,
    Name = "rock",
    CretedAt = DateTime.Now
};

Category.CreatCategory(cat1);
Category.CreatCategory(cat2);
Category.CreatCategory(cat3);
Category.CreatCategory(cat4);

Console.WriteLine();
Console.WriteLine("After Creting: ");
Console.WriteLine();

foreach (var c in Category.GetCategory())
{
    Console.WriteLine($"{c.Id} | {c.Name} | {c.CretedAt}");
}


List<Category> categories = Category.GetCategory();
Post? categor = Post.GetPostByName("Наука"); 

Console.WriteLine();
Console.WriteLine("Lookin categoriya by name");
Console.WriteLine();

if(categor == null)
{
    Console.WriteLine("Post not found");
}
else
{
    Console.WriteLine(categor.Title);
}

Category.DeletePost(4);

Console.WriteLine();
Console.WriteLine("After deleting categor");
Console.WriteLine();

foreach (var p in Category.GetCategory())
{
    Console.WriteLine($"{p.Id} {p.Name}");
}