using BiometricEnroller.Events;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Interfaces
{
    // keep the logic of rendering windows separate from the viewmodel
    public interface IWindowService
    {
        int ShowPopup(ViewModelBase viewModel); // returns window handle
        EventHandler<PopupTaskCompletedEventArgs> PopupTaskCompleted { get; }
    }
}
