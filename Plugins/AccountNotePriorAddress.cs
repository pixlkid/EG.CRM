using EG.CRM.Base;
using Microsoft.SqlServer.Server;
using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EG.CRM.Plugins
{
    public class AccountNotePriorAddress : BasePlugin
    {
        public override void Action(IPluginExecutionContext context, IOrganizationService service, ITracingService trace)
        {
            try
            {
                // get the account entity that is triggering this plugin
                Entity account = context.GetEntity("account");
                if (account == null) return;


                // get the pre-image data from the account
                /*
                    Name: AccountAddressInfo
                    EntityAlias: acct
                    Attributes:
                        address1_line1
                        address1_line2
                        address1_line3
                        address1_city
                        address1_stateorprovince
                        address1_postalcode
                        address1_country
                 */

                // log the pre-image data to the trace viewer, and build the note content
                /* Example trace log output:
                    Pre-Image Key: acct
                     - Attribute: address1_city = San Antonio
                     - Attribute: address1_country = USA
                     - Attribute: address1_line1 = 111 Street one
                     - Attribute: address1_line2 = Suite 200
                     - Attribute: address1_postalcode = 78109
                     - Attribute: address1_stateorprovince = TX
                 */
                var preImageData = context.PreEntityImages.ToList();
                var noteContent = "Prior Address Information:\n";
                foreach (var kvp in preImageData)
                {
                    // log the entity's defined alias
                    trace.Trace($"Pre-Image Key: {kvp.Key}");

                    // acquire the undlerlying entity (table)
                    var entity = kvp.Value;
                    foreach (var attr in entity.Attributes)
                    {
                        // log each attribute listed in the pre-image
                        trace.Trace($" - Attribute: {attr.Key} = {attr.Value}");

                        // append to the note content
                        noteContent += $"{attr.Key} = {attr.Value}\n";
                    }
                }

                // debugging data example using the trace viewer
                trace.Trace($"Testing pre-image value");
                trace.Trace($"Pre-image test value: {context.GetPreImageField("acct", "address1_line1")}");


                // create a note (annotation) to store the prior address information
                var note = new Entity("annotation");
                note["subject"] = "Address Change";
                note["notetext"] = noteContent;
                note["objectid"] = new EntityReference("account", account.Id);
                service.Create(note);
            }
            catch (Exception ex)
            {
                trace.Trace(ex.Message);
                throw;
            }
        }
    }
}
