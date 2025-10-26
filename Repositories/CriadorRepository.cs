using YouTubeAPI.Models;
using YouTubeAPI.Data;

namespace YouTubeAPI.Repositories
{
    public class CriadorRepository : ICriadorRepository
    {
        private readonly AppDbContext _context;

        public CriadorRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Criador criador)
        {
            _context.Criadores.Add(criador);
            _context.SaveChanges();
        }

        public IEnumerable<Criador> GetAll()
        {
            return _context.Criadores.ToList();
        }
    }
}