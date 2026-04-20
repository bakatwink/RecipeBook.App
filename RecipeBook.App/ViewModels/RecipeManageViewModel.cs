using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;
using RecipeBook.App.ViewModels.Abstractions;
using RecipeBook.Core.Context;
using RecipeBook.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.App.ViewModels
{
    internal class RecipeManageViewModel : ViewModelTemplate
    {
        #region fields
        string _title = string.Empty;
        Category[] _categories;
        int _cookTime;

        string[] _difficulties;
        int _selectedDifficulty;

        List<Ingredient> _ingridients;
        string _ingredientName;

        List<RecipeStep> _steps;
        string _stepDescription;

        #endregion
        public RecipeManageViewModel()
        {
            _title = string.Empty;
            _categories = App.ctx.categories.ToArray();
            _cookTime = 0;
            _difficulties = new string[] { "Easy", "Medium", "Hard" };
            _ingridients = new List<Ingredient>();
            _steps = new List<RecipeStep>();
        }
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        public Category[] Categories { get => _categories; }
        public List<Ingredient> Ingredients 
        {
            get => _ingridients; 
            set
            {
                _ingridients.Add(new Ingredient(_ingredientName));
                OnPropertyChanged(nameof(Ingredients));
            }
        }
        public List<RecipeStep> Steps
        {
            get => _steps;
            set
            {
                _steps.Add(new RecipeStep(_stepDescription));

            }
        }

        
    }
}
