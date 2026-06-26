using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using AutoKeyboardMacro.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Windows.System;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace AutoKeyboardMacro.ViewModels
{

    public partial class MainPageViewModel : ObservableObject
    {

        private readonly RuntimeService _runtimeService;
        private readonly IHotkeyService _hotkeyService;
        private readonly KeyboardService _keyboardService;
      
        public ObservableCollection<KeyboardDevice> Keyboards { get; } = [];



        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EmptyStateVisibility))]
        [NotifyPropertyChangedFor(nameof(KeyboardDetailsVisibility))]
        [NotifyPropertyChangedFor(nameof(NoHasSelectedKeyboard))]
        [NotifyPropertyChangedFor(nameof(NoMacrosVisibility))]
        private KeyboardDevice? selectedKeyboard;

        [ObservableProperty]
        private string lastKeyPressed = "-";

        [ObservableProperty]
        private string lastKeyboardPressed = "-";

        [ObservableProperty]
        private string activeKeyboardName = "-";

        [ObservableProperty]
        private bool isListeningModeActive = false;

        public MainPageViewModel(
             RuntimeService runtimeService,
             IHotkeyService hotkeyService,
             KeyboardService keyboardService
                
           )
        {
            _runtimeService = runtimeService;
            _hotkeyService = hotkeyService;
            _keyboardService = keyboardService;
           
      


            _runtimeService.OnKeyPressed += AlPresionarTeclaEnSistema;
        }


        public bool NoHasSelectedKeyboard => SelectedKeyboard is null;

        public Visibility EmptyStateVisibility =>
            SelectedKeyboard is null ? Visibility.Visible : Visibility.Collapsed;

        public Visibility KeyboardDetailsVisibility =>
            SelectedKeyboard is not null ? Visibility.Visible : Visibility.Collapsed;

        public Visibility NoMacrosVisibility =>
    SelectedKeyboard?.Hotkeys?.Count == 0 ? Visibility.Visible : Visibility.Collapsed;



        public async Task InitializeAsync(RawInputKeyboardRouter router)
        {
            var saved = await _keyboardService.GetAllAsync();
            foreach (var kb in saved)
                Keyboards.Add(kb);

         
        }



        [RelayCommand]
        private async Task StartListeningModeAsync()
        {
            await Task.Delay(200);
            IsListeningModeActive = true;
            Debug.WriteLine("[ViewModel] Modo Escucha Activado. Presiona una tecla en el teclado deseado...");

        }
        private void AlPresionarTeclaEnSistema(nint hDevice, ushort vKey,
                                         string keyName, KeyboardDevice? keyboardInfo)
        {
            App.DispatcherQueue.TryEnqueue(async () =>
            {
                LastKeyPressed = keyName;
                if (keyboardInfo == null)
                {
                    await _keyboardService.SyncAsync();
                    return;
                }

                LastKeyboardPressed = keyboardInfo.Name;

               
                if (!IsListeningModeActive) return;

                IsListeningModeActive = false;

              
                var existing = Keyboards.FirstOrDefault(k =>
                    k.Vid == keyboardInfo.Vid && k.Pid == keyboardInfo.Pid);

                if (existing == null)
                {
                  
                    var registered = await _keyboardService.RegisterIfNewAsync(keyboardInfo);
                    Keyboards.Add(registered);
                    existing = registered;
                    OnPropertyChanged(nameof(NoMacrosVisibility));
                }

                SelectedKeyboard = existing;
                ActiveKeyboardName = existing.Name;
                IsListeningModeActive = false;
                OnPropertyChanged(nameof(IsListeningModeActive));
            });
        }
        [RelayCommand]
        private async Task AgregarMacro()
        {
            if (SelectedKeyboard == null) return;

            var nuevoMacro = new HotkeyBinding
            {
                Id = Guid.NewGuid(),
                DeviceId = SelectedKeyboard.DeviceId,
                KeyCode = (ushort)VirtualKey.F1,
                ActionType = MacroActionType.LaunchProgram,
                Value = "notepad.exe"
            };

          
            SelectedKeyboard.Hotkeys.Add(nuevoMacro);

         
            _hotkeyService.Register(nuevoMacro);

          
            //await _keyboardRepository.SaveAsync(SelectedKeyboard);

          
            OnPropertyChanged(nameof(NoMacrosVisibility));
            Debug.WriteLine($"[ViewModel] Macro F1 asignado y guardado en LiteDB para {SelectedKeyboard.Name}");
        }
    } 
}