namespace RecetteApp.Models
{
    public class RecetteIngredient
    {
        public int RecetteId { get; set; }
        public int IngredientId { get; set; }
        public string? Quantite { get; set; }
    }
}