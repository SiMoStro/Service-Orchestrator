using System;
using System.Collections.Generic;
using System.Text;

namespace Service.RestEndPoint
{
    internal sealed class RegisterDeviceRequest
    {
        public string UserId { get; set; } = "";

        public string Token { get; set; } = "";
    }

}
