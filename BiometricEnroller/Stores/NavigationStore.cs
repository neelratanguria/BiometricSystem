using BiometricEnroller.Interfaces;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Stores
{
    public class NavigationStore
    {
        private readonly IWindowService _windowService;
        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnCurrentViewModelChanged();
            }
        }

        public event Action CurrentViewModelChanged;

        public NavigationStore(IBiometricRepo biometricRepo, IWindowService windowService)
        {
            _currentViewModel = new ManufacturerSelectionViewModel(this, biometricRepo, windowService);
            _windowService = windowService;
        }

        private void OnCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
    }
}
