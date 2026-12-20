using Service;
using Service.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NpcFileManagerPlugin
{
    public class NpcFileManagerPlugin : PluginBase
    {
        public static IApplication Application { get; private set; }

        public NpcFileManagerPlugin()
        {
            Name = "NpcFileManager";
        }

        public override void OnLoad(IApplication application)
        {
            base.OnLoad(application);

            Application = application;
            application.RestApi.Register("POST", "/api/npc_today_list", new FileRequestHandler());
            application.RestApi.Register("GET", "/api/npc_pdf_get", new NpcFileDownload());
        }
    }
}
