using DelegateTask.Models;
using DelegateTask.Services;



CategoryService categoryService = new();
ProductService productService = new();


categoryService.GetAll().Add(new Category { Id = 1, Name = "Aspaz", CreatedDate = DateTime.Now });
categoryService.GetAll().Add(new Category { Id = 2, Name = "Ofisiant", CreatedDate = DateTime.Now });

productService.GetAll().Add(new Product { Id = 1, Name = "Terlan", Color = "Mavi", Weight = 67, Description = "Qisa qol", Price = 25, CreatedDate = DateTime.Now });
productService.GetAll().Add(new Product { Id = 2, Name = "Fexri", Color = "Yasil", Weight = 65, Description = "Uzunqol", Price = 16, CreatedDate = DateTime.Now });

var categories = categoryService.Search("paz");
var products = productService.Search("an");


categories.ForEach(c => Console.WriteLine($"Found Category: {c.Name}"));
products.ForEach(p => Console.WriteLine($"Found Product: {p.Name}"));


var cat = categoryService.GetById(1);
Console.WriteLine(cat.Name);

productService.Delete(1);
