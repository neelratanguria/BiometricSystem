using BiometricEnroller.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Interfaces
{
    // cannot have one interface for all device services as they could have wildly different implementations
    // this might seem over the top but having an interface for future testing is a bonus
    public interface IDeviceService
    {
        bool ConnectToDevice();
        DeviceInfo GetDeviceInfo();
        Task<EnrolmentResult> Enrol();
        // subscribe to this event if device service returns an image during/after the enrolment process
        event EventHandler<BiometricImageEventArgs> ImageProduced;
    }
}
