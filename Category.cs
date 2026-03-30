namespace Task;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime CretedAt { get; set; }

    private static List<Category> _category = new List<Category>();

    public static void CreatCategory(Category category)
    {
        if (category == null)
        {
            return;
        }

        _category.Add(category);
    }

    public static List<Category> GetCategory()
    {
        return _category;
    }

    public static Category? GetcategoryById(int id)
    {
        foreach (var item in _category)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    public static Category? GetCategoryByName(string name)
    {
        foreach (var item in _category)
        {
            if (item.Name == name)
            {
                return item;
            }
        }
        return null;
    }

    public static List<Category> GetCategoryByDate(DateTime dateTime)
    {
        List<Category> newDatetime = new List<Category>();
        foreach (var item in _category)
        {
            if (item.CretedAt == dateTime.Date)
            {
                newDatetime.Add(item);
            }
        }
        return newDatetime;
    }

    public static void DeletePost(int id)
    {
        if (_category == null)
        {
            Console.WriteLine("Spisoli posto kholiya!");
            return;
        }
        foreach (var item in _category)
        {
            if (item.Id == id)
            {
                _category.Remove(item);
                return;
            }
        }
    }
}