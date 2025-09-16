using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Events
{
    public class PopupTaskCompletedEventArgs : EventArgs
    {
        public int Handle { get; set; }

        public PopupTaskCompletedEventArgs(int handle)
        {
            Handle = handle;
        }
    }
}
