using System;
using EG.CRM.Base;
using Microsoft.Xrm.Sdk;

namespace EG.CRM.Plugins
{
    public class AccountCreateDataRecord : BasePlugin
    {
        public override void Action(IPluginExecutionContext context, IOrganizationService service, ITracingService trace)
        {
            try 
            {
                // validate inputs
                if (context == null) return;
                if (service == null) return;
                if (trace == null) return;

                // get the account entity
                Entity targetEntity = context.GetEntity("account");
                if (targetEntity == null) return;

                // check if the account's flag to create a data record is true
                if(targetEntity.GetField<bool>("eg_plugin_create_data_record", false) == true)
                {
                    // create a new late bound data record, and associate it to this account
                    service.Create(new Entity("eg_custom_data")
                    {
                        ["eg_account"] = new EntityReference("account", targetEntity.Id),
                        ["eg_name"] = $"Plugin generated data record",
                        ["eg_string"] = "this is a plugin generated string",
                        ["eg_string_email"] = "sample.email@noemail.com",
                        ["eg_string_url"] = "https://www.google.com",
                        ["eg_string_phone"] = "123-555-1212",
                        ["eg_multi_line_string"] = "This is a multi-line string \nwith a line break in it.",
                        ["eg_string_text_area"] = "This is a text area that is like a multi-line string but only allows 4000 characters max.",
                        ["eg_whole_number"] = 100,
                        ["eg_decimal"] = 100.55555m,
                        ["eg_float"] = 100.0d,
                        ["eg_currency"] = new Money(100.5555m),
                        ["eg_date_no_timezone"] = DateTime.UtcNow.Date.AddHours(0),
                        ["eg_date_user_local"] = DateTime.UtcNow.Date.AddHours(0),
                        ["eg_date_time_no_timezone"] = DateTime.UtcNow.Date.AddHours(12),
                        ["eg_date_time_user_local"] = DateTime.UtcNow.Date.AddHours(12),
                        ["eg_boolean"] = true,
                        ["eg_option_set_local"] = new OptionSetValue((int)dataOptions.Item1),
                        ["eg_option_set_global"] = new OptionSetValue((int)dataOptions.Item2),
                        ["eg_multi_select_option_set"] = new OptionSetValueCollection {
                            new OptionSetValue((int)dataOptions.Item1),
                            new OptionSetValue((int)dataOptions.Item2)
                        }
                     });

                    // reset the account's data record creation flag to false
                    targetEntity.SetField<bool>("eg_plugin_create_data_record", false);
                }
            } 
            catch (Exception ex)
            {
                trace.Trace(ex.Message);
                throw;
            }
        }

        private enum dataOptions 
        {
            Item1 = 122100000,
            Item2 = 122100001,
            Item3 = 122100002
        }
    }
}
