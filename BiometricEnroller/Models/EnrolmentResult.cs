using BiometricEnroller.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Models
{
    public class EnrolmentResult
    {
        public EnrolmentResultType Result { get; init; }
        public int Quality { get; set; }
        public string Payload { get; init; }
        public string Manufacturer { get; init; }
    }
}
