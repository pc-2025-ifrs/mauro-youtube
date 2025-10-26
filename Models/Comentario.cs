namespace YouTubeAPI.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;

        public DateTime DataComentario { get; set; }
        public int Likes { get; set; }
        
        public int VideoId { get; set; }
        public int CriadorId { get; set; }
    }
}