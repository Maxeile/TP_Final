using Microsoft.AspNetCore.Mvc;
using RecetteApp.Data;
using RecetteApp.Models;
using RecetteApp.Services;
using System.Linq;

namespace RecetteApp.Controllers
{
    public class RecetteController : Controller
    {
        private readonly RecetteService _service;
        private readonly RecetteDbContext _context;

        // Injection
        public RecetteController(RecetteService service, RecetteDbContext context)
        {
            _service = service;
            _context = context;
        }

        // READ

        public IActionResult All()
        {
            // DTO
            var recettes = _service.GetAllRecettes();
            return View(recettes);
        }

        public IActionResult Detail(int id)
        {
           
            var recetteDto = _service.GetRecetteById(id);
            if (recetteDto == null) return NotFound();

            ViewBag.AllIngredients = _context.Ingredients.ToList();

            return View(recetteDto);
        }

        // ROUTE PAR NOM (pour les cards Home)
        public IActionResult ByName(string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
                return BadRequest();

            // Recherche insensible à la casse (évite soucis Majuscules/minuscules)
            var recette = _context.Recettes
                .FirstOrDefault(r => r.Nom.ToLower() == nom.ToLower());

            if (recette == null)
                return NotFound();

            return RedirectToAction("Detail", new { id = recette.Id });
        }

        //CREATE

        public IActionResult Create()
        {
            ViewBag.Action = "/Recette/Create";
            return View("Formulaire", new Recette());
        }

        [HttpPost]
        public IActionResult Create(Recette recette)
        {
            _context.Recettes.Add(recette);
            _context.SaveChanges();
            return RedirectToAction("All");
        }

        //UPDATE

        public IActionResult Update(int id)
        {
            var recette = _context.Recettes.FirstOrDefault(r => r.Id == id);
            if (recette == null) return NotFound();

            ViewBag.Action = "/Recette/Update/" + id;
            return View("Formulaire", recette);
        }

        [HttpPost]
        public IActionResult Update(int id, Recette recette)
        {
            if (id != recette.Id) return BadRequest();

            _context.Recettes.Update(recette);
            _context.SaveChanges();
            return RedirectToAction("All");
        }

        //DELETE

        public IActionResult Delete(int id)
        {
            var recette = _context.Recettes.FirstOrDefault(r => r.Id == id);
            if (recette == null) return NotFound();

            _context.Recettes.Remove(recette);
            _context.SaveChanges();
            return RedirectToAction("All");
        }

        //LIER UN INGREDIENT A UNE RECETTE

        [HttpPost]
        public IActionResult AddIngredient(int recetteId, int ingredientId, string quantite)
        {
            // Evite d'ajouter 2 fois le même ingrédient
            var exists = _context.RecetteIngredients
                .FirstOrDefault(x => x.RecetteId == recetteId && x.IngredientId == ingredientId);

            if (exists != null)
            {
                // Si déjà présent, on met à jour la quantité
                exists.Quantite = quantite;
            }
            else
            {
                // Sinon, on crée le lien
                var link = new RecetteIngredient
                {
                    RecetteId = recetteId,
                    IngredientId = ingredientId,
                    Quantite = quantite
                };

                _context.RecetteIngredients.Add(link);
            }

            _context.SaveChanges();
            return RedirectToAction("Detail", new { id = recetteId });
        }

        // SUPPRIMER UN INGREDIENT D'UNE RECETTE 

        public IActionResult RemoveIngredient(int recetteId, int ingredientId)
        {
            var link = _context.RecetteIngredients
                .FirstOrDefault(x => x.RecetteId == recetteId && x.IngredientId == ingredientId);

            if (link != null)
            {
                _context.RecetteIngredients.Remove(link);
                _context.SaveChanges();
            }

            return RedirectToAction("Detail", new { id = recetteId });
        }
    }
}