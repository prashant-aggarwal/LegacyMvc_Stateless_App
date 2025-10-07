using System.Web;
using System.Web.Mvc;

namespace LegacyMvc_Stateless_App
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
