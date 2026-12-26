using Comments.Server.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Attachment> Attachments { get; set; }
    public AppDbContext(
       DbContextOptions<AppDbContext> options)
       : base(options)
    {
        Database.EnsureCreated();
    }
    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
      @"Server=tcp:comments.database.windows.net,1433;Initial Catalog=Comments;Persist Security Info=False;User ID=Lloyder;Password=f2BpA24SpVF@@Qe;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
    }
}