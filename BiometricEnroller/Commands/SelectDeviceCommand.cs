using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Commands
{
    public class SelectDeviceCommand : CommandBase
    {
        private readonly DeviceSelectionViewModel _viewModel;

        public SelectDeviceCommand(DeviceSelectionViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
        }
    }
}
