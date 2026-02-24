using Microsoft.EntityFrameworkCore;
using RecetteApp.Models;

namespace RecetteApp.Data
{
    public class RecetteDbContext : DbContext
    {
        public RecetteDbContext(DbContextOptions<RecetteDbContext> options) : base(options)
        {
        }

        public DbSet<Recette> Recettes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<RecetteIngredient> RecetteIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== Table recette =====
            modelBuilder.Entity<Recette>(entity =>
            {
                entity.ToTable("recette");
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Id).HasColumnName("id");
                entity.Property(r => r.Nom).HasColumnName("nom");
                entity.Property(r => r.Description).HasColumnName("description");
                entity.Property(r => r.TempsPreparation).HasColumnName("temps_preparation");
                entity.Property(r => r.Difficulte).HasColumnName("difficulte");
            });

            // ===== Table ingredient =====
            modelBuilder.Entity<Ingredient>(entity =>
            {
                entity.ToTable("ingredient");
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Id).HasColumnName("id");
                entity.Property(i => i.Nom).HasColumnName("nom");
            });

            // ===== Table recette_ingredient (liaison) =====
            modelBuilder.Entity<RecetteIngredient>(entity =>
            {
                entity.ToTable("recette_ingredient");

                // ✅ clé primaire composée
                entity.HasKey(e => new { e.RecetteId, e.IngredientId });

                // ✅ mapping colonnes
                entity.Property(e => e.RecetteId).HasColumnName("recette_id");
                entity.Property(e => e.IngredientId).HasColumnName("ingredient_id");
                entity.Property(e => e.Quantite).HasColumnName("quantite");
            });
        }
    }
}