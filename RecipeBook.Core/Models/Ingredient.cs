using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Core.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        private List<Recipe> recipes { get; set; }
        public Ingredient(string name)
        {
            Name = name;
        }
        public Ingredient()
        {
            Name = string.Empty;
        }
    }
}
