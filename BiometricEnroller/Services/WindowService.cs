using BiometricEnroller.Interfaces;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BiometricEnroller.Views.Windows;
using BiometricEnroller.Events;

namespace BiometricEnroller.Services
{
    public class WindowService : IWindowService
    {
        private Dictionary<int, Window> _windows;
        public EventHandler<PopupTaskCompletedEventArgs> PopupTaskCompleted { get; }

        public WindowService()
        {
            _windows = new Dictionary<int, Window>();
            PopupTaskCompleted += OnPopupTaskCompleted;
        }

        // create window and return handle to be used to de-render later
        public int ShowPopup(ViewModelBase viewModel)
        {
            Window window;
            int handle;
            switch (viewModel)
            {
                case EnrolmentViewModel enrolmentViewModel:
                    window = new EnrolmentWindow(enrolmentViewModel);
                    handle = _windows.Count == 0 ? 1 : _windows.Keys.Max() + 1;
                    _windows[handle] = window;
                    break;
                default:
                    throw new Exception();
            }

            window.Show();

            return handle;
        }

        private void OnPopupTaskCompleted(object? sender, PopupTaskCompletedEventArgs e)
        {
            try
            {
                int handle = e.Handle;
                _windows[handle].Close();
                _windows.Remove(e.Handle);
            }
            catch(Exception ae)
            {

            }
        }
    }
}
