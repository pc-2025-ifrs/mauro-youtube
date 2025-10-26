using YouTubeAPI.Models;

namespace YouTubeAPI.Repositories
{
    public interface IVideoRepository
    {
        void Add(Video video);
        IEnumerable<Video> GetAll();
    }
}