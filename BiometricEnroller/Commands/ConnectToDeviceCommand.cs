using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BiometricEnroller.Commands
{
    public class ConnectToDeviceCommand : CommandBase
    {
        private readonly IDeviceService _deviceService;
        private readonly EnrolmentViewModel _viewModel;

        public ConnectToDeviceCommand(EnrolmentViewModel viewModel, IDeviceService deviceService)
        {
            _deviceService = deviceService;
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            bool isConnected = _deviceService.ConnectToDevice();
            _viewModel.IsConnected = isConnected;

            if (!isConnected)
            {
                MessageBox.Show("Failed to connect to device");
                return;
            }

            // navigate
        }
    }
}
