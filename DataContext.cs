using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

public class DataContext : DbContext
{
  // Represents the Blogs table
  public DbSet<Blog> Blogs { get; set; }

  // Represents the Posts table
  public DbSet<Post> Posts { get; set; }

  // Adds a new blog and saves changes
  public void AddBlog(Blog blog)
  {
    this.Blogs.Add(blog);
    this.SaveChanges();
  }

  // Removes a blog and saves changes
  public void DeleteBlog(Blog blog)
  {
    this.Blogs.Remove(blog);
    this.SaveChanges();
  }

  // Updates an existing blog's name
  public void EditBlog(Blog UpdatedBlog)
  {
    // Retrieve the existing blog from the database
    Blog blog = Blogs.Find(UpdatedBlog.BlogId)!;

    // Update fields
    blog.Name = UpdatedBlog.Name;

    this.SaveChanges();
  }

  // Configure EF Core to use SQL Server with connection string from appsettings.json
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    var configuration = new ConfigurationBuilder()
            .AddJsonFile($"appsettings.json");

    var config = configuration.Build();

    // Read connection string from configuration
    optionsBuilder.UseSqlServer(@config["Blogs:ConnectionString"]);
  }
}
