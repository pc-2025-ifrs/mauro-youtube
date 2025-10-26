namespace YouTubeAPI.Models
{
    public class Video
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        
        public string Url { get; set; } = string.Empty;
        public int DuracaoEmSegundos { get; set; }
        public DateTime DataPublicacao { get; set; }

        public int CriadorId { get; set; }
    }
}