using System;
using System.Collections.Generic;
using System.Text;
using Suivi.Models;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Suivi.ViewModels
{
    internal class MainViewModel
    {
        public ObservableCollection<Habit> Habits { get; } = new();

        private string _newHabitName = "";
        public string NewHabitName
        {
            get => _newHabitName;
            set
            {
                _newHabitName = value;

            }
        }
    }
}
