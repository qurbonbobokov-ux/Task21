

using System;
using Categories;

Category category1 = new Category()
{
    Id = 1,
    Name = "propebly",
    CreatedAt = DateTime.Now
};

Category category2 = new Category()
{
    Id = 2,
    Name = "Sucsessifuly",
    CreatedAt = DateTime.Now
};


Category.CreateCategory(category1);
Category.CreateCategory(category2);

System.Console.WriteLine();
System.Console.WriteLine("After creatin category");
System.Console.WriteLine();

foreach (var cate in Category.GetCategories())
{
    Console.WriteLine($"{cate.Id} {cate.Name}");
}

List<Category> cates = Category.GetCategories();
Category cateByName = Category.GetCategoryByName("Propebly");


System.Console.WriteLine("Find post by category");


if(cateByName == null)
{
    System.Console.WriteLine("Category not found");
}
else
{
    System.Console.WriteLine(cateByName.Name);
}

Category.DeleteCategory(1);


System.Console.WriteLine("After deleting category");


foreach (var cate in Category.GetCategories())
{
    Console.WriteLine($"{cate.Id} {cate.Name}");
}
