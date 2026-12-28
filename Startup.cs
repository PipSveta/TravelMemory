using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TravelMemory.Startup))]
namespace TravelMemory
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
