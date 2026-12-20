using Service.Api;
using Service.Descriptors;
using Service.Rest;
using System.Text.Json;

namespace Service.RestEndPoint
{
    public sealed class NotificationController : IRestHandler
    {
        public NotificationController()
        {
        }

        public HttpResponse Handler(HttpRequest request)
        {
            SendNotificationRequest data = JsonSerializer.Deserialize<SendNotificationRequest>(request.Body);

            return new HttpResponse
            {
                StatusCode = 200,
                Body = "{\"sent\":true}"
            };
        }
    }
}
