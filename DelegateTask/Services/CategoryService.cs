using DelegateTask.Exceptions;
using DelegateTask.Models;
using DelegateTask.Services.Interfaces;

namespace DelegateTask.Services;

public class CategoryService : IBaseService<Category>
{
    public delegate bool SearchDelegate(Category category);

    private readonly List<Category> _categories = new();

    public List<Category> GetAll()
    {
        return _categories;
    }

    public Category GetById(int id)
    {
        SearchDelegate search = new SearchDelegate(SearchById);

        Category category = _categories.Find(delegate (Category c)
        {
            return search(c);
        });

        if (category == null)
            throw new NotFoundException("Category not found");

        return category;

        bool SearchById(Category c)
        {
            return c.Id == id;
        }
    }

    public void Delete(int id)
    {
        Category item = GetById(id);
        _categories.Remove(item);
    }

    public List<Category> Search(string name)
    {
        SearchDelegate search = new SearchDelegate(SearchByName);

        List<Category> result = _categories.FindAll(delegate (Category c)
        {
            return search(c);
        });

        return result;

        bool SearchByName(Category c)
        {
            if (c.Name != null)
            {
                if (c.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

    }

    public void Add(Category category)
    {
        _categories.Add(category);
    }
}
