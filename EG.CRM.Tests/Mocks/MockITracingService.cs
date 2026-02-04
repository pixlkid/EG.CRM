using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace EG.CRM.Tests.Mocks
{
    internal class MockITracingService : ITracingService
    {
        public void Trace(string format, params object[] args)
        {
            return;
        }
    }
}
