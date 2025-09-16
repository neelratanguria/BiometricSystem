using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiometricEnroller.Models.DataTransfer
{
    public record BaseEnrolmentDto
    (
        string signature,
        string bodyPart,
        string manufacturer
    );

}
