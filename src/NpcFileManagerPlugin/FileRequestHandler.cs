using PluginApi.Descriptors;
using PluginApi.Rest;
using System.Text.Json;

namespace NpcFileManagerPlugin
{
    internal class FileRequestHandler : IRestHandler
    {
        public HttpResponse Handler(HttpRequest request)
        {
            HttpResponse reply = new HttpResponse();
            BodyData body = new BodyData();

            if (NpcFileManagerPlugin.Application == null)
            {
                body.Values.Add("message", "NCP directory not initialized");
                reply.SetNotFound();
            }
            else
            {

                ActivityOfTheDay? aotd = Utilities.GetActivityOfTheDay(DateTime.Now);
                if (aotd == null)
                {
                    body.Values.Add("message", $"Activity of the day not found for day [{DateTime.Now.ToString("dd/mm/YYYY")}]");
                    reply.SetNotFound();
                }
                else
                {
                    body.Values.Add("message", $"Activity of the day found for day [{DateTime.Now.ToString("dd/mm/YYYY")}]");
                    if (aotd.Items != null)
                    {
                        foreach (DownloadedItem item in aotd.Items)
                        {
                            body.Values.Add($"item_{item.Guid}", JsonSerializer.Serialize(item));
                        }
                    }
                    reply.SetOk();
                }
            }

            reply.Body = body.ToJson();
            return reply;
        }
    }
}
