using RecetteApp.Data;
using RecetteApp.DTOs;
using System.Linq;

namespace RecetteApp.Repository
{
    public class RecetteRepository
    {
        private readonly RecetteDbContext _context;

        public RecetteRepository(RecetteDbContext context)
        {
            _context = context;
        }

        //LISTE
        public List<RecetteShortDto> GetAll()
        {
            var recettes = _context.Recettes.ToList();

            var result = new List<RecetteShortDto>();

            foreach (var r in recettes)
            {
                result.Add(new RecetteShortDto
                {
                    Id = r.Id,
                    Nom = r.Nom,
                    TempsPreparation = r.TempsPreparation,
                    Difficulte = r.Difficulte
                });
            }

            return result;
        }

        //DETAIL
        public RecetteDetailDto? GetById(int id)
        {
            var recette = _context.Recettes.FirstOrDefault(r => r.Id == id);
            if (recette == null) return null;

            var links = _context.RecetteIngredients
                .Where(x => x.RecetteId == id)
                .ToList();

            var ingredientLines = new List<IngredientLineDto>();

            foreach (var link in links)
            {
                var ing = _context.Ingredients.FirstOrDefault(i => i.Id == link.IngredientId);
                if (ing != null)
                {
                    ingredientLines.Add(new IngredientLineDto
                    {
                        IngredientId = ing.Id,
                        Nom = ing.Nom,
                        Quantite = link.Quantite
                    });
                }
            }

            return new RecetteDetailDto
            {
                Id = recette.Id,
                Nom = recette.Nom,
                Description = recette.Description,
                TempsPreparation = recette.TempsPreparation,
                Difficulte = recette.Difficulte,
                Ingredients = ingredientLines
            };
        }
    }
}