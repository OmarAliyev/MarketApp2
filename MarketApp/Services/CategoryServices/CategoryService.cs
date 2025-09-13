using MarketApp.Context;
using MarketApp.Entities;

namespace MarketApp.Services.CategoryServices;

class CategoryService : ICategoryService
{
    MarketDbContext _context;

    public CategoryService(MarketDbContext context)
    {
        _context = context;
    }

    public void CreateCategory(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
    }

    public void DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);
        if (category != null)
        {
            category.IsDeleted = true;
            category.DeletedDate = DateTime.Now;
        }
        _context.SaveChanges();
    }

    public List<Category> GetAllCategories()
    {
        return _context.Categories.Where(c => !c.IsDeleted).ToList();
    }

    public Category GetCategoryById(int id)
    {
        return _context.Categories.Find(id);
    }

    public void UpdateCategory(int id)
    {

        var category = _context.Categories.Find(id);
        if (category != null)
        {
            Console.Write("Yeni ad daxil edin: ");
            string? newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                category.Name = newName;
                category.UpdatedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }
        else
        {
            Console.WriteLine("Bu ID-li category tapılmadı!");
        }
    }
}
