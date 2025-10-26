namespace YouTubeAPI.Models
{
    public class Criador
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Canal { get; set; } = string.Empty;

        public int Inscritos { get; set; }
        public DateTime DataCriacaoCanal { get; set; }
    }
}