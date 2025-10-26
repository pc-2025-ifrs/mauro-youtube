using YouTubeAPI.Models;
using YouTubeAPI.Data;

namespace YouTubeAPI.Repositories
{
    public class VideoRepository : IVideoRepository
    {
        private readonly AppDbContext _context;

        public VideoRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Video video)
        {
            _context.Videos.Add(video);
            _context.SaveChanges();
        }

        public IEnumerable<Video> GetAll()
        {
            return _context.Videos.ToList();
        }
    }
}