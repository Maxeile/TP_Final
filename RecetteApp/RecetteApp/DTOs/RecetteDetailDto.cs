namespace RecetteApp.DTOs
{
    public class RecetteDetailDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string? Description { get; set; }
        public int? TempsPreparation { get; set; }
        public string? Difficulte { get; set; }

        public List<IngredientLineDto> Ingredients { get; set; } = new();
    }

    public class IngredientLineDto
    {
        public int IngredientId { get; set; }
        public string Nom { get; set; } = "";
        public string? Quantite { get; set; }
    }
}