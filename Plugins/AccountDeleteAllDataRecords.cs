using EG.CRM.Base;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Linq;

namespace EG.CRM.Plugins
{
    public class AccountDeleteAllDataRecords : BasePlugin
    {
        public override void Action(IPluginExecutionContext context, IOrganizationService service, ITracingService trace)
        {
            try
            {
                // get the account entity
                Entity targetEntity = context.GetEntity("account");
                if (targetEntity == null) return;

                // check if the account's flag to create a data record is true
                if (targetEntity.GetField<bool>("eg_plugin_delete_data_records", false) == true)
                {

                    // get all the data records associated to this account using a query expression
                    // https://learn.microsoft.com/en-us/power-apps/developer/data-platform/org-service/queryexpression/overview
                    var query = service.GetData(new QueryExpression("eg_custom_data")
                    {
                        ColumnSet = new ColumnSet("eg_custom_dataid"),
                        Criteria = new FilterExpression
                        {
                            Conditions =
                            {
                                new ConditionExpression("eg_account", ConditionOperator.Equal, targetEntity.Id)
                            }
                        }
                    });

                    //// get all records using a fetch query
                    //var fetchQuery = service.FetchData(new FetchExpression(
                    //    $@"<fetch>
                    //      <entity name='eg_custom_data'>
                    //        <attribute name='eg_custom_dataid' />
                    //        <filter>
                    //          <condition attribute='eg_account' operator='eq' value='{targetEntity.Id}' />
                    //        </filter>
                    //      </entity>
                    //    </fetch>"));


                    // loop through the data records and delete them
                    foreach (var dataRecord in query)
                    {
                        service.Delete("eg_custom_data", dataRecord.Id);
                    }

                    // reset the account's data record deletion flag to false
                    // we send an update since the execution of this plugin update request should be asynchronous
                    service.Update(new Entity("account")
                    {
                        Id = targetEntity.Id,
                        ["eg_plugin_delete_data_records"] = false
                    });
                }
            }
            catch (Exception ex)
            {
                trace.Trace(ex.Message);
                throw;
            }
        }
    }
}
