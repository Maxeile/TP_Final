using Microsoft.AspNetCore.Mvc;
using RecetteApp.Data;
using RecetteApp.Models;
using System.Linq;

namespace RecetteApp.Controllers
{
    public class IngredientController : Controller
    {
        private readonly RecetteDbContext _context;

        public IngredientController(RecetteDbContext context)
        {
            _context = context;
        }

        //LISTE
        public IActionResult All()
        {
            var ingredients = _context.Ingredients.ToList();
            return View(ingredients);
        }

        //DETAIL
        public IActionResult Detail(int id)
        {
            var ingredient = _context.Ingredients.FirstOrDefault(i => i.Id == id);
            if (ingredient == null) return NotFound();

            return View(ingredient);
        }

        //CREATE
        public IActionResult Create()
        {
            ViewBag.Action = "/Ingredient/Create";
            return View("Formulaire", new Ingredient());
        }

        [HttpPost]
        public IActionResult Create(Ingredient ingredient)
        {
            _context.Ingredients.Add(ingredient);
            _context.SaveChanges();
            return RedirectToAction("All");
        }

        //UPDATE
        public IActionResult Update(int id)
        {
            var ingredient = _context.Ingredients.FirstOrDefault(i => i.Id == id);
            if (ingredient == null) return NotFound();

            ViewBag.Action = "/Ingredient/Update/" + id;
            return View("Formulaire", ingredient);
        }

        [HttpPost]
        public IActionResult Update(int id, Ingredient ingredient)
        {
            if (id != ingredient.Id) return BadRequest();

            _context.Ingredients.Update(ingredient);
            _context.SaveChanges();

            return RedirectToAction("All");
        }

        //DELETE
        public IActionResult Delete(int id)
        {
            var ingredient = _context.Ingredients.FirstOrDefault(i => i.Id == id);
            if (ingredient == null) return NotFound();

            _context.Ingredients.Remove(ingredient);
            _context.SaveChanges();

            return RedirectToAction("All");
        }
    }
}