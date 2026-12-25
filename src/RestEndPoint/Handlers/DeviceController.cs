using System.Text.Json;
using PluginApi.Rest;
using PluginApi.Descriptors;

namespace Service.RestEndPoint
{
    public sealed class DeviceController : IRestHandler
    {
        public DeviceController()
        {
        }

        public HttpResponse Handler(HttpRequest request)
        {
            var data = JsonSerializer.Deserialize<RegisterDeviceRequest>(request.Body);

            if (data == null || string.IsNullOrEmpty(data.Token))
            {
                return new HttpResponse { StatusCode = 400, Body = $"{DateTime.Now:HH:mm:ss}" };
            }

            return new HttpResponse
            {
                StatusCode = 200,
                Body = "{\"status\":\"ok\"}"
            };
        }
    }
}
