using YouTubeAPI.Models;
using YouTubeAPI.Data;

namespace YouTubeAPI.Repositories
{
    public class ComentarioRepository : IComentarioRepository
    {
        private readonly AppDbContext _context;

        public ComentarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Comentario comentario)
        {
            _context.Comentarios.Add(comentario);
            _context.SaveChanges();
        }

        public IEnumerable<Comentario> GetAll()
        {
            return _context.Comentarios.ToList();
        }
    }
}