using System;
using System.Collections.Generic;
using System.Text;

namespace Service.RestEndPoint
{
    internal sealed class SendNotificationRequest
    {
        public string UserId { get; set; } = "";

        public string Title { get; set; } = "";

        public string Body { get; set; } = "";
    }
}
