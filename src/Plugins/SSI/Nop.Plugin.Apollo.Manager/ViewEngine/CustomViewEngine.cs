using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Razor;
using Nop.Services.Plugins;
using Nop.Core.Infrastructure;

using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Plugin.Apollo.Manager.Services;

namespace Nop.Plugin.Apollo.Manager.ViewEngine
{
    /// <summary>
    /// Google Analytics plugin
    public class CustomViewEngine : IViewLocationExpander
    {

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            //nothing to do here.
        }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            // Only need to load the view locations for Admin functions when the plugin is installed and enabled

            var pluginService = EngineContext.Current.Resolve<IPluginService>();
            var apolloManagerService = EngineContext.Current.Resolve<IApolloManagerService>();
            var plugin = pluginService.GetPluginDescriptorBySystemNameAsync<IPlugin>(ApolloManagerDefaults.SystemName, LoadPluginsMode.All);
            var enabled = EngineContext.Current.Resolve<ApolloManagerSettings>().Enabled;
            if (enabled && plugin != null)
            {

                if (context.AreaName == "Admin")
                {
                    //if (context.ControllerName == "CustomCustomer" && context.ViewName == "List")
                    //{
                    //    viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/Admin/Organisation/Company/List.cshtml" }.Concat(viewLocations);
                    //}

                    //else 
                    //if (context.ViewName == "_AdminScripts")
                    //{
                    //    viewLocations = new[] {
                    //            $"~/Plugins/SSI.Apollo.Manager/Views/Admin/Shared/{context.ViewName}.cshtml"
                    //        }.Concat(viewLocations);
                    //}
                    //else 
                    if ((context.ControllerName == "Order" || context.ControllerName == "CustomOrder") && context.ViewName == "List")
                    {
                        viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/Admin/Orders/List.cshtml" }.Concat(viewLocations);
                    }
                    else if ((context.ControllerName == "Order" || context.ControllerName == "CustomOrder") && context.ViewName == "Edit")
                    {
                        viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/Admin/Orders/Edit.cshtml" }.Concat(viewLocations);
                    }
                    else if (context.ControllerName == "Customer" && context.ViewName == "_CreateOrUpdate.Orders")
                    {
                        viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/Admin/Organisation/Shared/_CreateOrUpdate.Orders.cshtml" }.Concat(viewLocations);
                    }
                }
                else if (context.ViewName == "Details" && context.ControllerName == "Order")
                {
                    var supportedStoreTheme = apolloManagerService.GetSupportedStoreTheme().GetAwaiter().GetResult();
                    viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/FrontView/Shared/Themes/" + supportedStoreTheme + "/Order/Details.cshtml" }.Concat(viewLocations);
                }
                else if (context.ViewName == "CustomerOrders" && context.ControllerName == "Order")
                {
                    var supportedStoreTheme = apolloManagerService.GetSupportedStoreTheme().GetAwaiter().GetResult();
                    viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/FrontView/Shared/Themes/" + supportedStoreTheme + "/Order/CustomerOrders.cshtml" }.Concat(viewLocations);
                }
                else if (context.ViewName == "Alert")
                {
                    viewLocations = new string[] {
                        $"~/Areas/Admin/Views/Shared/Alert.cshtml",
                    }.Concat(viewLocations);
                }
                else if (context.ControllerName == "ApolloManager")
                {
                    if (context.ViewName == "Table")
                    {
                        viewLocations = new[] {
                            $"~/Areas/Admin/Views/Shared/Table.cshtml"
                        }.Concat(viewLocations);
                    }
                    else if (context.ViewName == "_Table.Definition")
                    {
                        viewLocations = new[] {
                            $"~/Areas/Admin/Views/Shared/_Table.Definition.cshtml"
                        }.Concat(viewLocations);
                    }
                    else if (context.ViewName == "_GridLocalization")
                    {
                        viewLocations = new[] {
                            $"~/Areas/Admin/Views/Shared/_GridLocalization.cshtml"
                        }.Concat(viewLocations);
                    }
                }
                else if (context.AreaName == null)
                {
                    if (context.ControllerName == "Customer" && context.ViewName == "Info")
                    {
                        var supportedStoreTheme = apolloManagerService.GetSupportedStoreTheme().Result;
                        viewLocations = new[] { $"~/Plugins/SSI.Apollo.Manager/Views/FrontView/Shared/Themes/" + supportedStoreTheme + "/Customer/Info.cshtml" }.Concat(viewLocations);
                    }
                }
            }
            
            return viewLocations;
        }
    }
}