using Microsoft.Xrm.Sdk;
using System;
using System.Diagnostics;
using System.Linq;

namespace EG.CRM.Base
{
    /// <summary>
    /// Base class to simplify plugin development.
    /// https://learn.microsoft.com/en-us/power-apps/developer/data-platform/tutorial-write-plug-in
    /// </summary>
    public abstract class BasePlugin : IPlugin
    {
        /// <summary>
        /// Primary method called by the CRM platform.
        /// </summary>
        public void Execute(IServiceProvider serviceProvider)
        {
            try
            {

                // Has information from the originating message that triggered this plugin execution
                IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

                // Contains the connection to the organization service for communications. Handles CRUD activities
                IOrganizationServiceFactory serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
                IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

                // CRM's internal logging service for backend process exception handling. This process must be enabled and configured to capture execution data
                ITracingService trace = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

                // prevent infinite loops from plugins triggering themselves
                if (context.Depth > 10) throw new InvalidPluginExecutionException("The plugin execution has detected an infinite loop.");

                // call the main action method implemented in derived classes
                Action(context, service, trace);

            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException($"Error: {ex.Message}: Stack Trace: {ex.StackTrace}", ex);
            }
        }

        public abstract void Action(IPluginExecutionContext context, IOrganizationService service, ITracingService trace);
    }
}
