using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;

namespace AutoKeyboardMacro.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm partial property syntax.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        public ObservableCollection<KeyboardDevice> Keyboards { get; } = [];

        public ObservableCollection<Macro> macros { get; } = [];

        private readonly IKeyboardDetectionService _keyboardDetectionService;

        public MainPageViewModel(
            IKeyboardDetectionService keyboardDetectionService)
        {
            _keyboardDetectionService = keyboardDetectionService;
        }

        public bool HasSelectedKeyboard => SelectedKeyboard is not null;
        public Visibility KeyboardDetailsVisibility =>
      SelectedKeyboard is null
          ? Visibility.Collapsed
          : Visibility.Visible;

        partial void OnSelectedKeyboardChanged(KeyboardDevice? value)
        {
            OnPropertyChanged(nameof(KeyboardDetailsVisibility));
        }
        [ObservableProperty]
        private KeyboardDevice? selectedKeyboard;

        [RelayCommand]
        private async Task DetectKeyboards()
        {
            Keyboards.Clear();

            var keyboards =
                await _keyboardDetectionService.GetKeyboardsAsync();

            Console.WriteLine("Servicio ejecutado");
            foreach (var keyboard in keyboards)
            {
                Keyboards.Add(keyboard);
            }
        }

    }
}
