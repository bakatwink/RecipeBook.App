using RecipeBook.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RecipeBook.App.Views
{
    /// <summary>
    /// Логика взаимодействия для RecipeManageWindow.xaml
    /// </summary>
    public partial class RecipeManageWindow : Window
    {
        public RecipeManageWindow()
        {
            InitializeComponent();
            DataContext = new RecipeManageViewModel();
        }
    }
}
