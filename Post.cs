public class Post
{
  public int PostId { get; set; }          // Primary key for Post
  public string? Title { get; set; }       // Title of the post
  public string? Content { get; set; }     // Body/content of the post

  public int BlogId { get; set; }          // Foreign key linking to Blog
  public Blog? Blog { get; set; }          // Navigation property to parent Blog
}
