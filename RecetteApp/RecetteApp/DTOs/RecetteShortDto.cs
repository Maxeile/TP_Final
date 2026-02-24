namespace RecetteApp.DTOs
{
    public class RecetteShortDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public int? TempsPreparation { get; set; }
        public string? Difficulte { get; set; }
    }
}