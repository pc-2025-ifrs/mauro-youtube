using Microsoft.EntityFrameworkCore;
using YouTubeAPI.Models;

namespace YouTubeAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Video> Videos { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Criador> Criadores { get; set; }
    }
}