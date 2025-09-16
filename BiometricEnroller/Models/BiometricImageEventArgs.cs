using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace BiometricEnroller.Models
{
    public class BiometricImageEventArgs : EventArgs
    {
        public BitmapImage? Image { get; init; }
    }
}
