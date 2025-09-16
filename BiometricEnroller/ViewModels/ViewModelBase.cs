using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BiometricEnroller.Mvvm;

namespace BiometricEnroller.ViewModels
{
    public class ViewModelBase : ObservableObject
    {
        public virtual async Task OnAppearing()
        {

        }

        public virtual async Task OnDisappearing()
        {

        }
    }
}
