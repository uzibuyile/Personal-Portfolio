using System.Web;
using System.Web.Mvc;

namespace SanelisiweZibuyilePortfolio
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
