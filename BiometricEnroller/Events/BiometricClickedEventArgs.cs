using BiometricEnroller.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Events
{
    public class BiometricClickedEventArgs : EventArgs
    {
        public BiometricEnum BodyPart { get; set; }
        public bool IsChecked { get; set; }
        public bool IsEnrolled { get; set; }
        public BiometricClickedEventArgs(BiometricEnum bodyPart, bool isChecked, bool isEnrolled)
        {
            BodyPart = bodyPart;
            IsChecked = isChecked;
            IsEnrolled = isEnrolled;
        }
    }
}
