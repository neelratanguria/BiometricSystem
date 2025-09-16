using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using BiometricEnroller.Services;
using BiometricEnroller.Stores;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Commands
{
    public class NavigateCommand : CommandBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly IBiometricRepo _repo;
        private readonly IWindowService _windowService;
        public NavigateCommand(NavigationStore navigationStore, IBiometricRepo biometricRepo, IWindowService windowService) 
        {
            _repo = biometricRepo;
            _windowService = windowService;
            _navigationStore = navigationStore;

        }
        public override void Execute(object? parameter)
        {
            _navigationStore.CurrentViewModel = new ManufacturerSelectionViewModel(_navigationStore, _repo, _windowService);
        }
    }
}
