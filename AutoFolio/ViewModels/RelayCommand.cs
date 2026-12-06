// Author : Mathis Hernandez (xhernam00, 295585)
// Basic command class used to bind buttons in XAML to methods in ViewModels

using System;
using System.Windows.Input;

namespace AutoFolio.ViewModels
{
    public class RelayCommand : ICommand
    {
        private Action<object> executeAction;

        public RelayCommand(Action<object> action)
        {
            executeAction = action;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            executeAction(parameter);
        }
    }
}
