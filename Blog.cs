using System.ComponentModel.DataAnnotations;

public class Blog
{
  public int BlogId { get; set; }          // Primary key for Blog

  [Required]                                // Blog name must not be null/empty
  public string? Name { get; set; }

  public List<Post>? Posts { get; set; }    // Navigation property for related posts
}
