using EG.CRM.Plugins;
using EG.CRM.Tests.Mocks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using System;
using System.Runtime.Remoting.Contexts;

namespace EG.CRM.Tests
{
    [TestClass]
    public class AccountCreateDataRecordTests
    {
        IPluginExecutionContext context = new MockIPluginExecutionContext();
        IOrganizationService service = new MockIOrganizationService();
        ITracingService trace = new MockITracingService();
        AccountCreateDataRecord plugin = new EG.CRM.Plugins.AccountCreateDataRecord();

        // don't break on missing context
        [TestMethod]
        public void AccountCreateDataRecord_missingContext()
        {
            // update the local mocks to represent the test case

            // perform the test
            plugin.Action(null, service, trace);

            // evaluate the results
            // should not throw an exception
        }

        // don't break on missing service
        [TestMethod]
        public void AccountCreateDataRecord_missingService()
        {
            // update the local mocks to represent the test case

            // perform the test
            plugin.Action(context, null, trace);

            // evaluate the results
            // should not throw an exception
        }

        // don't break on missing trace
        [TestMethod]
        public void AccountCreateDataRecord_missingTrace()
        {
            // update the local mocks to represent the test case

            // perform the test
            plugin.Action(context, service, null);

            // evaluate the results
            // should not throw an exception
        }

        // don't break on missing target
        [TestMethod]
        public void AccountCreateDataRecord_missingTarget()
        {
            // update the local mocks to represent the test case
            context.InputParameters.Clear();

            // perform the test
            plugin.Action(context, service, trace);

            // evaluate the results
            // should not throw an exception
        }

        // dont break if target is not an account
        [TestMethod]
        public void AccountCreateDataRecord_targetNotAccount()
        {
            // update the local mocks to represent the test case
            context.InputParameters.Clear();
            context.InputParameters["Target"] = new Entity("contact");

            // perform the test
            plugin.Action(context, service, trace);

            // evaluate the results
            // should not throw an exception
        }

        // the accounts create data record flag is missing
        [TestMethod]
        public void AccountCreateDataRecord_accountCreateFlagIsMissing()
        {
            // update the local mocks to represent the test case
            context.InputParameters.Clear();
            context.InputParameters["Target"] = new Entity("account");
            // missing the flag in the execution context

            // perform & evaluate the test: the code uses GetField which throws InvalidPluginExecutionException when the attribute is missing
            Assert.ThrowsException<InvalidPluginExecutionException>(() => plugin.Action(context, service, trace));
        }

        // the accounts create data record flag is reset to false
        [TestMethod]
        public void AccountCreateDataRecord_accountFlagIsReset()
        {
            // update the local mocks to represent the test case
            context.InputParameters.Clear();
            context.InputParameters["Target"] = new Entity("account");
            ((Entity)context.InputParameters["Target"])["eg_plugin_create_data_record"] = true; // the flag is initially true

            

            // perform the test
            plugin.Action(context, service, trace);

            // evaluate the results
            Assert.IsTrue(((Entity)context.InputParameters["Target"]).GetAttributeValue<bool>("eg_plugin_create_data_record") == false);
        }
    }
}
