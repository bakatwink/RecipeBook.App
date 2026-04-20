using Microsoft.EntityFrameworkCore;
using RecipeBook.Core.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace RecipeBook.Core.Context
{
    public class RBContext : DbContext
    {
        public DbSet<Recipe> recipes { get; set; }
        public DbSet<Ingredient> ingredients { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<RecipeStep> recipeSteps { get; set; }

        public RBContext()
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RecipeBook;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30"));
        }
    }
}
