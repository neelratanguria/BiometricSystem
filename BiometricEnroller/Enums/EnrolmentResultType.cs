using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Enums
{
    public enum EnrolmentResultType
    {
        NetworkError,
        DeviceError,
        LowQuality,
        Timeout,
        Success
    }
}
