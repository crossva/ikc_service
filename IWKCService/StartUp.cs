using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(IWKCService.StartUp))]

namespace IWKCService
{
    public class StartUp
    {
        public void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application, visit http://go.microsoft.com/fwlink/?LinkID=316888
            Utilities.Network.NetworkDrive nd = new Utilities.Network.NetworkDrive();
            nd.MapNetworkDrive(@"\\10.130.9.15\e$", "I:", "administrator", "mybach");
        }
    }
}
