using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace UniversityStudentManagement
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
           
            AreaRegistration.RegisterAllAreas();

            
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            
            System.Data.Entity.Database.SetInitializer(new System.Data.Entity.DropCreateDatabaseIfModelChanges<Models.AppDbContext>());
        }
    }
}