using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using RecipeBook.App.ViewModels.Abstractions;
using RecipeBook.App.Views;
using RecipeBook.Core.Context;
using RecipeBook.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Markup;

namespace RecipeBook.App.ViewModels
{
    internal class MainViewModel : ViewModelTemplate
    {
        #region fields
        List<Recipe> _recipes = new List<Recipe>();
        object _selectedItem;
        string _searchString;
        #endregion

        #region ctor
        public MainViewModel(Window windowInstance)
        {
            _selectedItem = null!;
            _searchString = "";
            _recipes = App.ctx.recipes.ToList();
            base.WindowInstance = windowInstance;
            ByCategoryFilter = new ObservableCollection<string>(App.ctx.categories.Select(c => c.Name).ToArray());
            ByTimeFilter = new string[] { "любое", "до 15 минут", "до 30 минут", "до 60 минут" };
            
        }
        #endregion

        #region props
        public ObservableCollection<string> ByCategoryFilter { get; private set; }
        public string[] ByTimeFilter { get; private set; }
        public string SearchString
        {
            get => _searchString;
            set
            {
                _searchString = value;
                OnPropertyChanged(nameof(SearchString));
            }
        }

        public object SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
            }
        }

        public List<Recipe> Recipes
        {
            get => _recipes;
        }

        public Command AddCommand
        {
            get
            {
                return new Command(obj => ChangeWindow(new RecipeManageWindow()));
            }
        }
        #endregion

        
    }
}
