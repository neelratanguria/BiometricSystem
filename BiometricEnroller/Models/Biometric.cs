using BiometricEnroller.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Models
{
    public class Biometric
    {
        public string Signature { get; set; }
        public string Manufacturer { get; set; }
        public BiometricEnum BodyPart { get; init; }
    }
}
