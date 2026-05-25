using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(AgriMeds.Startup))]
namespace AgriMeds
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
