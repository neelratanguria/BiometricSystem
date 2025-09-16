using BiometricEnroller.Models.DataTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Interfaces
{
    public interface IBiometricRepo
    {
        Task<IEnumerable<BaseEnrolmentDto>> GetEnrolments();
        Task<IEnumerable<BaseEnrolmentDto>> EnrolBiometric(BaseEnrolmentDto enrolment);
        Task<IEnumerable<BaseEnrolmentDto>> UpdateBiometric(BaseEnrolmentDto enrolment);

    }
}
