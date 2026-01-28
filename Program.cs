using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

using var context = new BlogContext();
context.Database.EnsureCreated();
context.Blogs.Add(new Blog { Title = "Original" });
context.SaveChanges();

Console.WriteLine("=== Scenario A: Re-query ===");
var blog = context.Blogs.First();
context.Database.ExecuteSqlRaw("UPDATE Blogs SET Title = 'Changed' WHERE Id = 1");
var sameBlog = context.Blogs.First();
Console.WriteLine($"Title: {sameBlog.Title}");

Console.WriteLine();
Console.WriteLine("=== Scenario B: Attach ===");
context.Attach(new Blog { Id = 1, Title = "Attached" });

public class Blog
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public override string ToString() => $"Blog {{ Id = {Id}, Title = {Title} }}";
}

public class BlogContext : DbContext
{
    public DbSet<Blog> Blogs => Set<Blog>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options
        .UseSqlite("Data Source=demo.db")
        .AddInterceptors(new LoggingInterceptor());
}

public class LoggingInterceptor : IIdentityResolutionInterceptor
{
    public void UpdateTrackedInstance(IdentityResolutionInterceptionData data, EntityEntry existing, object newInstance)
        => Console.WriteLine($"Interceptor called: existing={existing.Entity}, new={newInstance}");
}
