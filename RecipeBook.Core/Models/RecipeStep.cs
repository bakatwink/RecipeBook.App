using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Core.Models
{
    public class RecipeStep
    {
        public int Id { get; set; }
        public Recipe Recipe { get; }
        public int RecipeId { get; set; }
        public int StepNumber { get; set; }
        public string Text { get; set; }
        public RecipeStep(string text)
        {
            Recipe = new Recipe();
            RecipeId = Recipe.Id;
            Text = text;
        }
        public RecipeStep()
        {
            Recipe = new Recipe();
            StepNumber = 0;
            Text = string.Empty;
        }
    }
    
}
