using PluginApi.Descriptors;
using PluginApi.Rest;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace NpcFileManagerPlugin
{
    internal class NpcFileDownload : IRestHandler
    {
        public HttpResponse Handler(HttpRequest request)
        {
            HttpResponse reply = new HttpResponse();
            BodyData body = new BodyData();

            BodyData? reqBody = JsonSerializer.Deserialize<BodyData>(request.Body);
            if (reqBody == null)
            {
                body.Values.Add("message", $"Request is malformed");
                reply.SetNotFound();
                return Pack(reply, body);
            }

            ActivityOfTheDay? aotd = Utilities.GetActivityOfTheDay(DateTime.Now);
            if (aotd == null)
            {
                body.Values.Add("message", $"Activity of the day not found for day [{DateTime.Now.Day}]");
                reply.SetNotFound();
                return Pack(reply, body);
            }

            reqBody.Values.TryGetValue("guid", out string? guidValue);
            if (guidValue == null)
            {
                body.Values.Add("message", $"Missing GUID in request");
                reply.SetBadRequest();
                return Pack(reply, body);
            }
            
            DownloadedItem? item = aotd.Items?.FirstOrDefault(i => i.Guid == guidValue);
            if (item == null)
            {
                body.Values.Add("message", $"Item with GUID [{guidValue}] not found in activity of the day");
                reply.SetNotFound();
                return Pack(reply, body);
            }

            string destDir = Path.Combine(NpcFileManagerPlugin.Application.Environment.NpcDirectory, "tmp");
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            string filename = Path.Combine(destDir, "download.pdf");
            
            try
            {
                if (File.Exists(filename))
                {
                    File.Delete(filename);
                }
                File.Copy(item.PathOnDisk, filename);
            }
            catch (Exception e)
            {
                body.Values.Add("message", $"Error occurred while copying file: {e.Message}");
                reply.SetInternalServerError();
                return Pack(reply, body);
            }
            
            body.Values.Add("url", NpcFileManagerPlugin.Application.Environment.UrlAddress + "/tmp/download.pdf");
            body.Values.Add("preview", item.FullImageUrl ?? string.Empty);
            reply.SetOk();
            return Pack(reply, body);
        }

        private HttpResponse Pack(HttpResponse reply,BodyData body)
        {
            reply.Body = body.ToJson();
            return reply;
        }
    }
}
