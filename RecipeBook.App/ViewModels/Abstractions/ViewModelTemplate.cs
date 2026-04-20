using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace RecipeBook.App.ViewModels.Abstractions
{
    internal class ViewModelTemplate : INotifyPropertyChanged
    {
        #region fields
        public event PropertyChangedEventHandler? PropertyChanged;
        

        protected Window WindowInstance = null!;

        
        #endregion

        protected virtual void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null) PropertyChanged.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        protected void DummyChange()
        {
            OnPropertyChanged("Dummy");
        }

        public void ChangeWindow(Window ChangingTo)
        {
            ChangingTo.ShowDialog();
        }

        
    }
}
