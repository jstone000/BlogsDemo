using NLog;
using System.ComponentModel.DataAnnotations;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

do
{
  // Display menu options to the user
  Console.WriteLine("Enter your selection:");
  Console.WriteLine("1) Display all blogs");
  Console.WriteLine("2) Add Blog");
  Console.WriteLine("3) Delete Blog");
  Console.WriteLine("4) Edit Blog");
  Console.WriteLine("Enter to quit");

  string? choice = Console.ReadLine();
  Console.Clear();

  // Log the user's menu selection
  logger.Info("Option {choice} selected", choice);

  if (choice == "1")
  {
    // display blogs
    var db = new DataContext();

    // Query all blogs ordered alphabetically
    var query = db.Blogs.OrderBy(b => b.Name);

    Console.WriteLine($"{query.Count()} Blogs returned");

    // Print each blog name
    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
  }
  else if (choice == "2")
  {
    // Add blog
    var db = new DataContext();

    // Prompt user for blog details and validate
    Blog? blog = InputBlog(db, logger);

    if (blog != null)
    {
      // Save blog to database
      db.AddBlog(blog);
      logger.Info("Blog added - {name}", blog.Name);
    }
  }
  else if (choice == "3")
  {
    // delete blog
    Console.WriteLine("Choose the blog to delete:");
    var db = new DataContext();

    // Retrieve selected blog
    var blog = GetBlog(db);

    if (blog != null)
    {
      // delete blog
      db.DeleteBlog(blog);
      logger.Info($"Blog (id: {blog.BlogId}) deleted");
    }
    else
    {
      logger.Error("Blog is null");
    }
  }
  else if (choice == "4")
  {
    // edit blog
    Console.WriteLine("Choose the blog to edit:");
    var db = new DataContext();

    // Retrieve blog to update
    var blog = GetBlog(db);

    if (blog != null)
    {
      // input updated blog info
      Blog? UpdatedBlog = InputBlog(db, logger);

      if (UpdatedBlog != null)
      {
        // Keep original BlogId so EF updates instead of inserting
        UpdatedBlog.BlogId = blog.BlogId;

        db.EditBlog(UpdatedBlog);
        logger.Info($"Blog (id: {blog.BlogId}) updated");
      }
    }
  }
  else if (String.IsNullOrEmpty(choice))
  {
    // Exit loop if user presses Enter
    break;
  }

  Console.WriteLine();

} while (true);

logger.Info("Program ended");


// Helper method to display blogs and return selected one
static Blog? GetBlog(DataContext db)
{
  // display all blogs
  var blogs = db.Blogs.OrderBy(b => b.BlogId);

  foreach (Blog b in blogs)
  {
    Console.WriteLine($"{b.BlogId}: {b.Name}");
  }

  // Parse user input into BlogId
  if (int.TryParse(Console.ReadLine(), out int BlogId))
  {
    // Retrieve blog or return null if not found
    Blog blog = db.Blogs.FirstOrDefault(b => b.BlogId == BlogId)!;
    return blog;
  }

  return null;
}


// Helper method to collect and validate blog input
static Blog? InputBlog(DataContext db, NLog.Logger logger)
{
  Blog blog = new();

  Console.WriteLine("Enter the Blog name");
  blog.Name = Console.ReadLine();

  // Validate using DataAnnotations
  ValidationContext context = new(blog, null, null);
  List<ValidationResult> results = [];

  var isValid = Validator.TryValidateObject(blog, context, results, true);

  if (isValid)
  {
    // check for unique name
    if (db.Blogs.Any(b => b.Name == blog.Name))
    {
      // generate validation error
      isValid = false;
      results.Add(new ValidationResult("Blog name exists", ["Name"]));
    }
    else
    {
      logger.Info("Validation passed");
    }
  }

  // Log validation errors
  if (!isValid)
  {
    foreach (var result in results)
    {
      logger.Error($"{result.MemberNames.First()} : {result.ErrorMessage}");
    }
    return null;
  }

  return blog;
}
