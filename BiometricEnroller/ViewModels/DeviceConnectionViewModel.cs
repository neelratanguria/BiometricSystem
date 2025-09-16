using BiometricEnroller.Commands;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BiometricEnroller.ViewModels
{
    public class DeviceConnectionViewModel : ViewModelBase
    {
        private readonly ManufacturerInfo _manufacturer;
        public ICommand ConnectToDeviceCommand { get; }
        public DeviceConnectionViewModel(ManufacturerInfo manufacturer, IDeviceService deviceService)
        {
            _manufacturer = manufacturer;
            //ConnectToDeviceCommand = new ConnectToDeviceCommand(this, deviceService);
        }
    }
}
