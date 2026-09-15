using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MemoApp.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public List<GameLevel> GameLevels { get; } = new(Enum.GetValues<GameLevel>());
        [ObservableProperty]
        private GameLevel _selectedLevel;

        [RelayCommand]
        public async Task NewGame()
        {
            await Shell.Current.GoToAsync($"MemoryPage?level={(int)SelectedLevel}");
        }
    }
}
