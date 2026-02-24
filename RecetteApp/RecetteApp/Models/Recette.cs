namespace RecetteApp.Models
{
    public class Recette
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string? Description { get; set; }
        public int? TempsPreparation { get; set; }
        public string? Difficulte { get; set; }
    }
}