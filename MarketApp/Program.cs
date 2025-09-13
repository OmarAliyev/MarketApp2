using MarketApp.Context;
using MarketApp.Entities;
using MarketApp.Services.CategoryServices;

namespace MarketApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using MarketDbContext context = new MarketDbContext();
            ICategoryService categoryService = new CategoryService(context);

            while (true)
            {
                Console.WriteLine("\n=== Choose your option ===");
                Console.WriteLine("1 - Add Category");
                Console.WriteLine("2 - All Categories");
                Console.WriteLine("3 - Get the category for Id");
                Console.WriteLine("4 - Update Category");
                Console.WriteLine("5 - Delete Category");
                Console.WriteLine("0 - Exit");
                Console.Write("Choose : ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Enter Category name: ");
                        string name = Console.ReadLine();
                        var category = new Category { Name = name };
                        categoryService.CreateCategory(category);
                        Console.WriteLine("Category Added");
                        break;

                    case "2":
                        var categories = categoryService.GetAllCategories();
                        foreach (var c in categories)
                        {
                            Console.WriteLine($"ID: {c.Id}, Name: {c.Name}, Created: {c.CreatedDate}");
                        }
                        break;

                    case "3":
                        Console.Write("Enter Id: ");
                        int idSearch = int.Parse(Console.ReadLine());
                        var found = categoryService.GetCategoryById(idSearch);
                        if (found != null)
                            Console.WriteLine($"ID: {found.Id}, Name: {found.Name}");
                        else
                            Console.WriteLine("CAtegory not found!");
                        break;

                    case "4":
                        Console.Write("Enter Id: ");
                        int idUpdate = int.Parse(Console.ReadLine());
                        categoryService.UpdateCategory(idUpdate);
                        Console.WriteLine("Update succesfully");
                        break;

                    case "5":
                        Console.Write("Enter Id: ");
                        int idDelete = int.Parse(Console.ReadLine());
                        categoryService.DeleteCategory(idDelete);
                        Console.WriteLine("Category deleted");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Wrong choice!");
                        break;
                }
            }
        }
    }
}
