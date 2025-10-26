using YouTubeAPI.Models;

namespace YouTubeAPI.Repositories
{
    public interface IComentarioRepository
    {
        void Add(Comentario comentario);
        IEnumerable<Comentario> GetAll();
    }
}