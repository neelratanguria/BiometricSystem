using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Models
{
    public class EnrolmentInfo
    {

        public IEnumerable<Biometric> Biometrics { get; set; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
    }

}
