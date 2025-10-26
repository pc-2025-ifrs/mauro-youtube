using YouTubeAPI.Models;

namespace YouTubeAPI.Repositories
{
    public interface ICriadorRepository
    {
        void Add(Criador criador);
        IEnumerable<Criador> GetAll();
    }
}