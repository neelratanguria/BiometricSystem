using BiometricEnroller.Commands;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BiometricEnroller.ViewModels
{
    public class ManufacturerSelectionViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly IBiometricRepo _biometricRepo;
        private readonly IWindowService _windowService;
        List<string> _manufacturers = new List<string> { "Hikvision, Morpho"};

        public IEnumerable<string> Manufacturers => _manufacturers;
        public ICommand SelectManufacturerCommand { get; }
        public ManufacturerSelectionViewModel(NavigationStore navigationStore, IBiometricRepo biometricRepo, IWindowService windowService)
        {
            _biometricRepo = biometricRepo;
            _navigationStore = navigationStore;
            SelectManufacturerCommand = new SelectManufacturerCommand(_navigationStore, biometricRepo, windowService);
            _windowService = windowService;
        }
    }
}
