using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Core.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public byte CookTimeMinutes { get; set; }
        public RecipeDifficulty Difficulty { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<RecipeStep> Steps { get; set; }
        public List<Ingredient> Ingredients { get; set; }

        public Category Category { get; set; }

        public Recipe(string title, string description, byte cookTimeMinutes, RecipeDifficulty difficulty, List<RecipeStep> steps, Category category, List<Ingredient> ingredients)
        {
            Title = title;
            Description = description;
            CookTimeMinutes = cookTimeMinutes;
            Difficulty = difficulty;
            Steps = steps;
            Ingredients = ingredients;
            CreatedAt = DateTime.Now;
            Category = category;
            CategoryId = Category.Id;
        }
        public Recipe()
        {
            Title = string.Empty;
            Description = string.Empty;
            CookTimeMinutes = 0;
            Difficulty = RecipeDifficulty.Easy;
            Steps = new List<RecipeStep>();
            Ingredients = new List<Ingredient>();
            CreatedAt = DateTime.Now;
            Category = new Category();
            CategoryId = Category.Id;
            
        }
    }
    public enum RecipeDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2
    }
}
