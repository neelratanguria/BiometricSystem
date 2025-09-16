using BiometricEnroller.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BiometricEnroller.ViewModels
{
    public class DeviceSelectionViewModel : ViewModelBase
    {
        private ManufacturerName _selectedManufacturer;
        public ICommand SelectDeviceCommand { get; }
        public ManufacturerName SelectedManufacturer
        {
            get => _selectedManufacturer; 
            set
            {
                SetProperty(ref _selectedManufacturer, value);
            }
        }
        public DeviceSelectionViewModel()
        {
            //SelectDeviceCommand = new SelectDeviceCommand();
        }
    }
}
