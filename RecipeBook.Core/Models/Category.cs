using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Core.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category(string name)
        {
            Name = name;
        }
        public Category()
        {
            Name = string.Empty;
        }
    }
}
